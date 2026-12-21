# Structure and naming

## Project names

| Kind | Name | Solution folder |
|---|---|---|
| Shared | `<S>.SharedKernel`, `<S>.Stateless`, `<S>.Utilities` | (root) |
| Domain | `<S>.Core`, `<S>.Core.<I>` | `Domain` (`Domain.External` for `-External`) |
| Application | `<S>.Application`, `<S>.Application.<I>` | `Application` |
| Infrastructure | `<S>.Infrastructure`, `<S>.Infrastructure.<I>` | `Infrastructure` |
| Identity providers | `<S>.Infrastructure.IdentityProvider.AzureAd` / `.Sqlite` | `Infrastructure.IdentityProvider` |
| Event bus (optional) | `<S>.Infrastructure.Events.RabbitMQ` | `Events` |
| Shared endpoint plumbing (made by the first integration) | `<S>.Endpoints.Services` | `Endpoints.Services` |
| Integration endpoints | `<S>.Endpoints.Services.<I>` | `Endpoints.Services` |
| Hosts | `<S>.Api`, `<S>.Api.<I>`, `<S>.Api.Microservices.<M>` | `Api` / `Api.Microservices` |
| Tests | `<S>.Tests`, `<S>.Integration.Tests` | `Tests` |

`<S>` is the solution name (`Contoso.Orders`). `<I>` is an integration name and may be dotted (`Inventory`, `Catalog.GraphQL`, `Catalog.GraphQL.Wrapper`). Class names use the **integration id**, which is `<I>` without dots (`CatalogGraphQL`), or `-Id` when given (`CatalogGraphQl`):

| Thing | Base | Integration |
|---|---|---|
| DbContext | `AppDbContext` | `<Id>DbContext` |
| Generic repository | `EfRepository<T>` : `IRepository<T>`, `IReadRepository<T>` | `Ef<Id>Repository<T>` : `I<Id>Repository<T>`, `I<Id>ReadRepository<T>` (interfaces in `SharedKernel/Interfaces/Repositories`) |
| DI entry points | `ServiceCollectionExtensions.AddInfrastructureServices / AddApplicationServices` | `<Id>ServiceCollectionExtensions.Add<Id>...` |
| Routes | `Routes : BaseRoutes` | `<Id>Routes : BaseRoutes` |
| Connection string | `Database:ConnectionString` | `Database:<Id>ConnectionString` |

## Names inside a project

| Item | Pattern | Example |
|---|---|---|
| Aggregate folder | `<Entity>Aggregate/` | `CustomerAggregate/Customer.cs` |
| Command | `<Verb><Entity>Command` + `<Verb><Entity>Command.Validator.cs` | `AddCustomerCommand`, `MakeCustomerObsoleteCommand` |
| Command handler (Application) | `<Command>Handler` in `<Entities>/Commands/` | `AddCustomerCommandHandler.cs` |
| Query | `Get<Entity>By<X>Query` / `Get<Entity>ListQuery` + `.Response.cs` `.Handler.cs` `.Validator.cs` | `GetCustomerByIdQuery.Handler.cs` |
| Record (DTO) | `<Entity>Record` (sealed record) | `CustomerRecord` |
| Specification | `<Entity>By<X>Spec`, `Active<Entities>Spec` | `CustomerByNameSpec` |
| Domain event / handler | `<Entity><PastTense>Event` / `...EventHandler` | `CustomerCreatedEvent` |
| Domain service | static class `<Entity><Concern>` | `CustomerCreation.CreateOrReactivate` |
| Errors | `Errors.<Entity>.<Reason>()` in `Errors/Errors.<Entity>.cs` | `Errors.Customer.IdDoesNotExist(id)` |
| Mappings | `Mappings.<Entity>.To<Entity>Record()` in `Mappings/Mappings.<Entity>.cs` | |
| Endpoint | `<Verb><Entity>[By<X>]` in `Controllers/<Entities>/` | `GetCustomerById.cs` |
| Endpoint request body | `<Endpoint>.Request.cs` → `<Endpoint>Request` | `UpdateCustomer.Request.cs` |
| EF configuration | `<Entity>Configuration` in `Data/Config/` (views: `Data/Config/Views/`) | |
| Route constant | plural entity, kebab path | `Customers = $"{ApiPrefix}/customers"` |
| Private fields | `_camelCase`, assigned from primary-constructor parameters | `private readonly IRepository<Customer> _customerRepository = customerRepository;` |
| Async methods | suffix `Async`; endpoints use `HandleAsync` | |

`.filenesting.json` in each project nests `X.Handler.cs`, `X.Response.cs`, `X.Validator.cs` and `X.Request.cs` under `X.cs` in Visual Studio.

## New solution (`-Mode new -Solution Contoso.Orders`)

```
Contoso.Orders/
├── Contoso.Orders.sln
├── .editorconfig
├── .gitignore
├── Contoso.Orders.SharedKernel/        Audit/ Authorizations/ Constants/ Data/Auditing/ Enums/ Extensions/ Helpers/
│                                       IntegrationEventBase/{Bus,Commands,Events}/ Interfaces/Repositories/ Options/
│                                       EntityBase.cs ValueObject.cs CommandBase.cs QueryBase.cs DomainEventBase.cs DomainEventDispatcher.cs
├── Contoso.Orders.Stateless/           (state machine library)
├── Contoso.Orders.Utilities/           Config/ (+ Authentications/) Result/ (Result<T>, Error, ErrorType)
├── Contoso.Orders.Core/
│   ├── AssemblyReference.cs
│   ├── Constants/Constants.cs
│   ├── Errors/Errors.cs                 public static partial class Errors { }
│   └── UserAggregate/
│       ├── User.cs  Role.cs  RoleValue.cs  UserRole.cs
│       ├── Commands/   AddUserCommand.cs  AddUserCommand.Validator.cs  UpdateUser...  DeactivateUser...
│       ├── Errors/Errors.User.cs
│       ├── Events/UserRolesUpdatedEvent.cs
│       ├── Services/Validation.cs
│       ├── Specifications/UserByIdWithAccessSpec.cs  UserByEmailWithAccessSpec.cs  UserByExternalIdWithAccessSpec.cs
│       └── ValueObjects/EmailAddress.cs
├── Contoso.Orders.Application/
│   ├── AssemblyReference.cs            (sealed)
│   ├── Behaviors/LoggingPipelineBehavior.cs  ValidationPipelineBehavior.cs
│   ├── Exceptions/ValidationPipelineBehaviorException.cs
│   ├── Mappings/Mappings.cs            public static partial class Mappings { }
│   ├── AuditLogEntries/  AuditLogEntryRecord.cs  Mappings/  Queries/ (GetAuditLogEntryById..., GetAuditLogEntryList..., ByActionType, ByCorrelationId, ...)
│   └── Users/            UserRecord.cs RoleRecord.cs  Commands/  Events/  Mappings/  Queries/
├── Contoso.Orders.Infrastructure/
│   ├── AssemblyReference.cs  EfRepository.cs  ServiceCollectionExtensions.cs
│   ├── Data/                           (see infrastructure-data.md)
│   │   ├── AppDbContext.cs  MigrationRestoreTemplate.txt
│   │   ├── Config/ (+ Views/)  Constants/  Helpers/  Interfaces/  MasterSeedData/Scripts/  Models/  Repositories/  Views/
│   ├── Email/FakeEmailSender.cs  SmtpEmailSender.cs
│   ├── FakeExternal/FakeExternalService.cs
│   └── IdentityProvider/IIdentityProvider.cs  IdentityProviderUser.cs
├── Contoso.Orders.Infrastructure.IdentityProvider.AzureAd/
│   ├── AzureAdIdentityProvider.cs  GraphApiHelper.cs  GraphApiException.cs  ServiceCollectionExtensions.cs
│   └── Configuration/AzureAdIdentityProviderConfig.cs  ...Settings.cs  ...SettingsHelper.cs
├── Contoso.Orders.Infrastructure.IdentityProvider.Sqlite/
│   ├── SqliteIdentityProvider.cs  AppDbContext.cs  User.cs  Role.cs  UserRole.cs  ServiceCollectionExtensions.cs
│   └── Configuration/SqliteIdentityProviderDbContextHelper.cs
├── Contoso.Orders.Api/
│   ├── Program.cs  ServiceCollectionExtensions.cs  ApplicationBuilderExtensions.cs  ConfigSections.cs  AssemblyReference.cs
│   ├── Authentications/ ApplicationContext.cs AuthenticationConfig.cs AuthorizeRolesAttribute.cs AzureSettings.cs IdentityProvider.cs
│   ├── Controllers/ EndpointBase.cs BaseRoutes.cs Routes.cs  AuditLogEntries/*.cs  Users/*.cs
│   ├── Correlation/ CorrelationIdMiddleware.cs CorrelationIdGenerator.cs ICorrelationIdGenerator.cs  Logging/
│   ├── Errors/ErrorPropertiesFactory/DefaultProblemDetailsFactory.cs
│   ├── Properties/launchSettings.json   wwwroot/index.html
│   └── appsettings.json  .Development.json  .UAT.json  .PreProd.json  .Production.json
├── Contoso.Orders.Tests/
│   ├── .runsettings  Usings.cs
│   ├── Architecture/ArchitectureTests.cs
│   ├── SharedKernel/EntityBaseTests.cs  ValueObjectTests.cs
│   ├── Utilities/Result/ResultFactoryTests.cs
│   └── Application/  Core/  Infrastructure/   (mirror the project under test)
└── Contoso.Orders.Integration.Tests/
    ├── Configuration.cs  Usings.cs  appsettings.json
    └── Infrastructure/IdentityProviders/IdentityProviderSqliteTests.cs
```

## Integration (`-Mode integration -Name Inventory`)

```
Contoso.Orders.Core.Inventory/              AssemblyReference.cs  Constants/  Errors/Errors.cs   (+ <Entity>Aggregate/ per aggregate)
Contoso.Orders.Application.Inventory/       AssemblyReference.cs  Mappings/Mappings.cs  AuditLogEntries/   (+ <Entities>/ per aggregate)
Contoso.Orders.Infrastructure.Inventory/    InventoryDbContext (Data/)  EfInventoryRepository.cs  InventoryServiceCollectionExtensions.cs
                                               Data/{Config,Constants,Helpers,Interfaces,MasterSeedData,Models,Repositories,Views}/
Contoso.Orders.Endpoints.Services.Inventory/ InventoryServiceCollectionExtensions.cs  Authentications/AuthorizeRolesAttribute.cs
                                               Controllers/InventoryRoutes.cs  Controllers/AuditLogEntries/  (+ Controllers/<Entities>/)
Contoso.Orders.Api.Inventory/               Program.cs  appsettings*.json  Properties/  wwwroot/      (thin host: calls AddInventory...)
Contoso.Orders.Endpoints.Services/             EndpointBase, BaseRoutes, Correlation, ProblemDetails, Authentications (shared by every integration; made once)
Contoso.Orders.SharedKernel/Interfaces/Repositories/IInventoryRepository.cs  IInventoryReadRepository.cs
```

The integration reuses the **base** Users/Roles (identity providers and `Core.UserAggregate`); it does not get its own IdentityProvider projects.

## Microservice (`-Mode microservice -Name Notifications`)

Same as an integration, but the host is `Contoso.Orders.Api.Microservices.Notifications` in the `Api.Microservices` solution folder. It is deployable on its own, with its own DbContext (`NotificationsDbContext`), connection string (`Database:NotificationsConnectionString`), Swagger and appsettings.

## Aggregate (`-Mode aggregate -Name Customer`)

```
<Core>/CustomerAggregate/
    Customer.cs
    Commands/AddCustomerCommand.cs  AddCustomerCommand.Validator.cs  UpdateCustomerCommand(.Validator).cs  MakeCustomerObsoleteCommand.cs
    Errors/Errors.Customer.cs
    Events/CustomerCreatedEvent.cs
    Services/CustomerCreation.cs
    Specifications/CustomerByIdSpec.cs  CustomerByNameSpec.cs  ActiveCustomersSpec.cs
<Application>/Customers/
    CustomerRecord.cs
    Commands/AddCustomerCommandHandler.cs  UpdateCustomerCommandHandler.cs  MakeCustomerObsoleteCommandHandler.cs
    Events/CustomerCreatedEventHandler.cs
    Mappings/Mappings.Customer.cs
    Queries/GetCustomerByIdQuery(.Response/.Handler/.Validator).cs  GetCustomerListQuery(.Response/.Handler).cs
<Infrastructure>/Data/Config/CustomerConfiguration.cs        + DbSet<Customer> Customers in #region Tables
<Api or Endpoints.Services.X>/Controllers/Customers/
    AddCustomer.cs  UpdateCustomer.cs  UpdateCustomer.Request.cs  MakeCustomerObsolete.cs  GetCustomerById.cs  GetCustomerList.cs
                                                             + Routes.Customers constant
```

## GraphQL wrapper (`-Mode graphql-wrapper -Name Catalog.GraphQL -Id CatalogGraphQl -Resource Product`)

An integration named `Catalog.GraphQL.Wrapper` (id `CatalogGraphQlWrapper`), plus per resource:

```
Contoso.Orders.Core.Catalog.GraphQL.Wrapper/
    Commands/GraphQlCommand.cs                 GraphQls/GraphQls.cs
    Product/
        ProductApiResponseRecord.cs  ProductResponseRecord.cs
        GraphQls/GraphQls.Product.cs           (Queries / Mutations as verbatim strings)
        QueryVariables/GetProductByIdQueryVariable.cs
        MutationVariables/CreateProductMutationVariable.cs  Bases/BaseProductVariable.cs  Variables/CreateProductVariable.cs
        Records/ProductCreateResponseRecord.cs  Records/Queries/...ByIdResponseRecord.cs  Records/Mutations/...CreateResponseRecord.cs
        Commands/AddProductCommand(.Validator).cs   Extensions/ProductExtensions.cs   Errors/Errors.Product.cs
Contoso.Orders.Infrastructure.Catalog.GraphQL.Wrapper/
    CatalogGraphQlWrapperGraphQlServiceCollectionExtensions.cs   (typed HttpClient per resource)
    ExternalServices/CatalogGraphQlProductApiExternalService.cs
    Interfaces/ExternalServices/ICatalogGraphQlProductApiExternalService.cs
Contoso.Orders.Application.Catalog.GraphQL.Wrapper/Products/  ProductRecord.cs  Commands/  Mappings/  Queries/
Contoso.Orders.Endpoints.Services.Catalog.GraphQL.Wrapper/Controllers/Products/  GetProductById.cs  CreateProduct.cs
Contoso.Orders.Utilities/Config/CatalogGraphQlWrapperConfiguration.cs
```
