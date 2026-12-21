# Coding standards per layer

The examples are what `-Mode aggregate` generates for an entity `Customer`. When writing code by hand, match them line for line in style.

## General C#

- File-scoped namespaces. The namespace equals the folder path (`<Solution>.Core.CustomerAggregate.Commands`).
- One public type per file, and the file is named after the type. Partial siblings use dots: `GetCustomerByIdQuery.Handler.cs`, `Errors.Customer.cs`.
- Use primary constructors for DI, copied into `private readonly` fields with an `_camelCase` name.
- Methods are async all the way down, with an `Async` suffix, taking a `CancellationToken` and calling `.ConfigureAwait(true)`.
- Guard arguments with `Ardalis.GuardClauses` (`Guard.Against.Null/NullOrEmpty`).
- **Don't throw for expected failures.** Return `Result<T>` with an `Error`. Exceptions are only for bugs and infrastructure faults.
- Structured logging only, with named PascalCase placeholders:
  ```csharp
  _logger.LogInformation("Customer created. GuidId: {GuidId} - Name: {Name}", notification.GuidId, notification.Name); // yes
  _logger.LogInformation($"Customer created {notification.Name}");                                                   // never
  ```
- `.editorconfig` is the formatting authority.

## Result<T> and errors (Utilities + Core)

`Result<T>` holds a value or a list of `Error`s. It converts implicitly from both, and is checked with `IsError` or `Match`. For "no value" outcomes use `Result<Success>` / `Created` / `Updated` / `Deleted`.

| ErrorType | HTTP (via `EndpointBase.Problem`) | Use for |
|---|---|---|
| Validation | 400 | input or business rule failed |
| Conflict | 409 | duplicates |
| NotFound | 404 | expected item missing |
| Unauthorized | 401 | no access |
| Failure / Unexpected | 500 | general / should not happen |

Errors are defined in the **domain**, per aggregate, with system-unique codes (the front-end switches on them):

```csharp
// Core/CustomerAggregate/Errors/Errors.Customer.cs
namespace Contoso.Orders.Core;

public static partial class Errors
{
    public static class Customer
    {
        public static Error IdDoesNotExist(long id) => Error.NotFound(code: "Customer.IdDoesNotExist", description: $"Customer Id {id} does not exist.");
        public static Error DuplicateName(string name) => Error.Validation(code: "Customer.DuplicateName", description: $"Customer '{name}' already exists.");
    }
}
```

## Core (domain)

**Entities and aggregates**
- Every entity inherits `EntityBase<TId>`. An aggregate root also implements `IAggregateRoot`. There is one folder per aggregate (`<Entity>Aggregate/`).
- Properties are `{ get; private set; }`. Add setters only when needed. Lists are exposed as `IReadOnlyList`/`IReadOnlyCollection` over a backing field, with methods to change them. An add method creates the child itself and doesn't accept one.
- Create through a static factory that returns `Result<T>`. EF gets a `protected` parameterless constructor.
- Behaviour lives on the entity (`Update`, `MakeObsolete`, `Reactivate`), not in handlers.
- Keep aggregates small: 1–3 entities, any number of value objects. Prefer value objects (`ValueObject`) over primitives. Reference other aggregates by Id, not by navigation.

```csharp
public class Customer : EntityBase<long>, IAggregateRoot
{
    public Guid GuidId { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    // Required by EF Core
    protected Customer() { }

    public static Result<Customer> Create(string name)
    {
        var newCustomer = new Customer { GuidId = Guid.NewGuid(), Name = name, IsActive = true };
        newCustomer.RegisterOrReplaceDomainEvent(new CustomerCreatedEvent(newCustomer.GuidId, name));
        return newCustomer;
    }

    public Result<Success> Update(string name) { Name = name; return Result.Success; }
    public void Reactivate() { IsActive = true; }
    public void MakeObsolete() { IsActive = false; }
}
```

**Commands and validators (Core)**
- A command inherits `CommandBase<T>`, where `T` is a primitive (`long`, `bool`, `Guid`), never a class. If the caller needs data back, the endpoint runs the command, then a query.
- Each command has a static `Create(...)` factory. The command class may be the endpoint's request body.
- `<Command>.Validator.cs` holds an `AbstractValidator<TCommand>` with syntax, type and security checks only, no business rules. Validators are picked up automatically and run before the handler (`ValidationPipelineBehavior`).

```csharp
public class AddCustomerCommand : CommandBase<long>
{
    public string Name { get; set; } = string.Empty;
    public static AddCustomerCommand Create(string name) => new AddCustomerCommand { Name = name };
}

public class AddCustomerCommandValidator : AbstractValidator<AddCustomerCommand>
{
    public AddCustomerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
```

**Specifications.** They are defined in Core and used in Application. The name ends in `Spec`. A single result uses `SingleResultSpecification<T>`, a list uses `Specification<T>`.

```csharp
public sealed class CustomerByNameSpec : SingleResultSpecification<Customer>
{
    public CustomerByNameSpec(string name)
    {
        Guard.Against.NullOrEmpty(name);
        Query.Where(customer => customer.Name == name);
    }
}
```

**Domain services** are static, stateless classes. They never inject repositories, never do I/O, and operate on the domain objects passed in (`CustomerCreation.CreateOrReactivate(name, existingValue)`).

**Domain events**
- Named in the past tense, they inherit `DomainEventBase` and carry primitives only.
- They are raised on the aggregate with `RegisterOrReplaceDomainEvent`, and dispatched by the DbContext **after** SaveChanges.
- An event can have several handlers.

## Application

- **Every class is `sealed`** (architecture test).
- Handlers orchestrate the use case: they load through repositories or specs, call entity or domain-service behaviour, and persist. They hold no business rules.
- Queries are `public sealed class XQuery : QueryBase<XQueryResponse>` with private setters and `Create(...)`. Each query has its **own** response type (`XQuery.Response.cs`), which never contains domain entities. Map entities to `sealed record ...Record` types through `Mappings.<Entity>`.
- A query validator (`XQuery.Validator.cs`, `public sealed`) lives in Application.
- Event handlers are named `<Event>Handler`, implement `INotificationHandler<TEvent>`, hold no domain logic, and may use repositories or external services.
- `Behaviors/` holds `LoggingPipelineBehavior` and `ValidationPipelineBehavior`, registered in the host's `AddMediatR`.

```csharp
public sealed class AddCustomerCommandHandler(IRepository<Customer> customerRepository) : IRequestHandler<AddCustomerCommand, Result<long>>
{
    private readonly IRepository<Customer> _customerRepository = customerRepository;

    public async Task<Result<long>> Handle(AddCustomerCommand request, CancellationToken cancellationToken)
    {
        var existingValue = await _customerRepository.FirstOrDefaultAsync(new CustomerByNameSpec(request.Name), cancellationToken).ConfigureAwait(true);
        var result = CustomerCreation.CreateOrReactivate(request.Name, existingValue);

        return await result.MatchAsync(
            value => PersistCustomerAsync(value, cancellationToken),
            error => Task.FromResult((Result<long>)error)
        ).ConfigureAwait(true);
    }
    // PersistCustomerAsync: AddAsync for new, SaveChangesAsync for reactivated
}

public sealed class GetCustomerByIdQueryHandler(IReadRepository<Customer> customerRepository) : IRequestHandler<GetCustomerByIdQuery, Result<GetCustomerByIdQueryResponse>>
{
    private readonly IReadRepository<Customer> _customerRepository = customerRepository;

    public async Task<Result<GetCustomerByIdQueryResponse>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.FirstOrDefaultAsync(new CustomerByIdSpec(request.Id), cancellationToken).ConfigureAwait(true);
        if (customer is null)
            return Errors.Customer.IdDoesNotExist(request.Id);

        return new GetCustomerByIdQueryResponse { Customer = Mappings.Customer.ToCustomerRecord(customer) };
    }
}
```

Repository choice:
- In the base projects, use `IRepository<T>` for writes and `IReadRepository<T>` for reads.
- In integration `X`, use `I<XId>Repository<T>` / `I<XId>ReadRepository<T>`, so each integration resolves its own DbContext.
- For views and stored procedures, use a custom interface in `Infrastructure/Data/Interfaces` (`IUserRepository`).

## Api / Endpoints.Services (endpoints)

- One endpoint per file, grouped by resource folder (`Controllers/Customers/`).
- The class is named for the action, inherits `EndpointBase(mediator)`, and has a class-level `[Route(Routes.Customers)]`. Authorization is `[AuthorizeRoles(RoleValue.Administrator, ...)]`, or `[AllowAnonymous]` only where intended (`AuthorizeFilter` is global).
- The method is always `HandleAsync`, with Swagger documentation: `[SwaggerOperation(Summary, Description, OperationId = "<Entity>.<Action>", Tags = ["<Entities>"])]`.
- Queries use `HttpGet` + `QueryAsync`. Commands use `HttpPost`/`HttpPut` + `CommandAsync`. Both return `OkResult(result)`, which maps `Result<T>` to `200` or ProblemDetails.
- Endpoints talk to MediatR only. They never inject repositories or services.
- When the route carries the id, the body is a `<Endpoint>.Request.cs` class, and the endpoint builds the command with `Create(id, ...)`.

```csharp
[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer)]
[Route(Routes.Customers)]
public class GetCustomerById(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get Customer by Id",
        Description = "Get Customer by Id",
        OperationId = "Customer.GetById",
        Tags = ["Customers"])
    ]
    public async Task<ActionResult<GetCustomerByIdQueryResponse>> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var query = GetCustomerByIdQuery.Create(id);
        var queryResult = await QueryAsync(query, cancellationToken).ConfigureAwait(true);
        return OkResult(queryResult);
    }
}
```

Routes are declared once per host or integration:

```csharp
public class Routes : BaseRoutes            // BaseRoutes: public const string ApiPrefix = "api";
{
    private const string AuditTrail = "audit-trail";
    private const string Auth = "auth";

    public const string AuditLogEntries = $"{ApiPrefix}/{AuditTrail}/log-entries";
    public const string Users = $"{ApiPrefix}/{Auth}/users";
    public const string Customers = $"{ApiPrefix}/customers";        // kebab-case, plural
}
```

Host wiring (`Program.cs`) follows the reference:
- Serilog with a correlation-id enricher.
- `AddControllers(o => o.Filters.Add(new AuthorizeFilter()))`.
- `AddConfigOptions`, `AddInfrastructureServices`, `AddApplicationServices`, `AddSwaggerGenWithAuth`.
- `UseCorrelationIdMiddleware`.
- Swagger, ReDoc and Scalar in Development or when `enableSwagger` is true.
- `UseAuthentication` / `UseAuthorization` / `MapControllers`.

New services are registered in `ServiceCollectionExtensions` at the `// <scaffold:register-services>` marker. New options go at `// <scaffold:config-options>`.

## Infrastructure

See [infrastructure-data.md](infrastructure-data.md). In short:
- one `IEntityTypeConfiguration` per entity, configuring every property explicitly;
- a `DbSet` only for aggregate roots;
- views and SQL as embedded scripts;
- custom repositories for views;
- external HTTP services behind interfaces, registered with typed `HttpClient`s.

## Tests

- MSTest (`[TestClass]`, `[TestMethod]`), with Moq for doubles.
- Test names follow `Method_Should_Expectation_When_Condition`, or `Subject_Should_...` for architecture tests.
- Folders mirror the project under test: `Tests/Core`, `Tests/Application`, `Tests/Infrastructure`, `Tests/SharedKernel`, `Tests/Utilities`.
- Architecture rules live in `Tests/Architecture/ArchitectureTests.cs`. Extend them when you add an integration.
- Integration tests read configuration from `appsettings.json` and Key Vault (`Configuration.cs`). The Sqlite identity-provider tests run locally without Azure.
