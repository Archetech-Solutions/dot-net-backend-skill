---
name: dotnet-ddd-scaffold
description: Scaffold and extend .NET 8 DDD / Clean Architecture solutions in the house standard. Use when asked to create a new .NET solution or API "using the skill" / "in our standard", or to add an integration, a microservice, an aggregate/entity (command, query, endpoint, EF config), RabbitMQ, or a GraphQL wrapper to such a solution. Also use as the coding standard when hand-writing code in these projects (naming, folders, project references, NuGet packages, endpoints, CQRS handlers, EF Core Data folder).
---

# .NET DDD scaffold (house standard)

The templates and the documents in `references/` define the standard. Everything this skill generates comes from the templates with the names filled in, and it builds and passes its tests as generated.

## What a new solution always contains

```
<Solution>/
├── <Solution>.sln                       (classic .sln, solution folders below)
├── .editorconfig  .gitignore
├── <Solution>.SharedKernel              shared code (EntityBase, ValueObject, CommandBase, QueryBase, DomainEvents, Audit, Specs base, HttpClient ext.)
├── <Solution>.Stateless                 shared code (state machine library)
├── <Solution>.Utilities                 shared code (Result<T>/Error, Config classes)
├── Domain/          <Solution>.Core                       entities (aggregates), commands + validators, specs, errors, events
├── Application/     <Solution>.Application                queries, handlers, records, mappings, MediatR behaviors
├── Infrastructure/  <Solution>.Infrastructure             AppDbContext, Data/ (Config, Views, SQL, seed, repositories), EfRepository, IIdentityProvider
├── Infrastructure.IdentityProvider/
│                    <Solution>.Infrastructure.IdentityProvider.AzureAd   Microsoft Graph implementation
│                    <Solution>.Infrastructure.IdentityProvider.Sqlite    local mock users/roles
├── Api/             <Solution>.Api                        host + endpoints (one class per endpoint), Serilog, ProblemDetails, Swagger/ReDoc/Scalar
└── Tests/           <Solution>.Tests                      MSTest + Moq + NetArchTest architecture rules
                     <Solution>.Integration.Tests          Key Vault config, IdentityProvider tests
```

Core and Infrastructure (EF Core DbContext, `Data/` structure, auditing, seed roles/users, views) exist **before** any business entity is added. Users, Roles and AuditLogEntries come with the base.

## How to use

1. Get from the user: solution name (PascalCase, dotted: `Contoso.Orders`), the parent folder, the first administrator's email (`-AdminEmail`), and any integrations, microservices or add-ons. Ask only for what is missing. If the user doesn't have a value yet, leave the placeholder (see [Placeholders](#placeholders)); never invent one or reuse one from another project. RabbitMQ and GraphQL are added **only when asked**.
2. Run `scripts/scaffold.ps1` (PowerShell 7). Each mode builds the solution at the end unless `-NoBuild`.
3. Add entities with `-Mode aggregate`, then write the real domain code by hand following [references/coding-standards.md](references/coding-standards.md).
4. Create the EF migration (see [references/infrastructure-data.md](references/infrastructure-data.md)), and fill in the placeholders.

| Want | Command (`-Solution` and `-Path` always required; `-Path` = solution folder except for `new`) |
|---|---|
| New solution | `scaffold.ps1 -Mode new -Solution Contoso.Orders -Path D:\src [-Title "Orders API"] [-AdminEmail you@company.com]` |
| Integration (own DbContext + host) | `-Mode integration -Name Inventory` → Core/Application/Infrastructure/Endpoints.Services/Api `.Inventory` |
| Integration, library only | `-Mode integration -Name Payroll -External` → Core/Application/Infrastructure in `*.External` folders, no host |
| Microservice | `-Mode microservice -Name Notifications` → same layers, host `Api.Microservices.Notifications` |
| Entity / aggregate | `-Mode aggregate -Name Customer [-Plural Customers] [-Target Inventory]` (no `-Target` = base projects) |
| RabbitMQ | `-Mode rabbitmq [-Target Inventory]` → `Infrastructure.Events.RabbitMQ`, wired into the host |
| GraphQL wrapper | `-Mode graphql-wrapper -Name Catalog.GraphQL -Id CatalogGraphQl -Resource Product` (run again with another `-Resource` to add one) |

The script never overwrites an existing file (it prints `skip (exists)`), so modes can be re-run and combined.

## Placeholders

Generated code holds no real people, tenants or secrets. The user supplies these; tell them which are still open when you finish.

| Placeholder | Where | Supplied by |
|---|---|---|
| `admin@example.com` | `UserSeedData.sql`, Sqlite mock provider and its integration test | `-AdminEmail` on `-Mode new` |
| `<tenant-id>`, `<client-id>`, `<enterprise-app-object-id>` | `Authentication` in each host's `appsettings.json` | the user's Entra app registration |
| `https://<your-key-vault>.vault.azure.net/` | `keyVaultUrl` in each host's `appsettings.json` | the user |
| `AppSecret` (not in any file) | Key Vault secret named `AppSecret` | the user, directly in Key Vault |
| empty `Database` connection strings | `appsettings.json` (Development uses LocalDB) | Key Vault / user secrets |
| `<rabbitmq-host>`, `<rabbitmq-username>`, empty password | `RabbitMQConfigurations`, after `-Mode rabbitmq` | the user; password in Key Vault |
| `https://<graphql-host>/`, empty credentials | `<Prefix>Wrapper`, after `-Mode graphql-wrapper` | the user; credentials in Key Vault |

Development runs with the placeholders as they are. With `identityProvider: Azure` (UAT, PreProd, Production) the host reads Key Vault at startup and **stops** until `keyVaultUrl` is real and the host's identity can read the vault. `Invalid URI: The hostname could not be parsed` at startup means `keyVaultUrl` is still the placeholder.

## Rules that are never broken

- **The shared code is not changed.** The Stateless folder keeps its `LICENSE` and `NOTICE` files. SharedKernel, Stateless, Utilities, Infrastructure.IdentityProvider.AzureAd and Infrastructure.IdentityProvider.Sqlite are the same in every solution, apart from the solution name and the administrator the Sqlite mock seeds (`-AdminEmail`). Don't edit, "fix", reformat or upgrade them while generating. For each integration the generator adds an `I<Id>Repository`/`I<Id>ReadRepository` file and a `<Id>ConnectionString` property in `DatabaseConfig`.
- **Names come from the solution name**: `<Solution>.<Layer>[.<Integration>]`. Layers: `Core`, `Application`, `Infrastructure`, `Endpoints.Services`, `Api`. Microservice host: `<Solution>.Api.Microservices.<Name>`. See [references/structure.md](references/structure.md).
- **References only point inwards**: Core → SharedKernel/Stateless/Utilities; Application → Core + Infrastructure; Api → everything. Integrations reference their base layer counterpart. Full matrix: [references/project-references.md](references/project-references.md). NetArchTest rules in `<Solution>.Tests/Architecture` enforce it.
- **Each package has a fixed project and version**: [references/nuget-packages.md](references/nuget-packages.md). Do not add a package to Core.
- **CQRS with MediatR 12**: commands (+ `.Validator.cs`) in Core next to the aggregate; queries (+ `.Response.cs`, `.Handler.cs`, `.Validator.cs`) in Application. Handlers are `public sealed`, primary-constructor, return `Result<T>` and never throw for business failures.
- **Errors** are `Errors.<Aggregate>.<Name>(...)` in a `public static partial class Errors`, built with `Error.NotFound/Validation/Conflict/...`; `EndpointBase` maps them to ProblemDetails.
- **One endpoint per file**: class named for the action (`GetCustomerById`), inherits `EndpointBase`, one `HandleAsync`, `[SwaggerOperation(Summary, Description, OperationId = "Area.Action", Tags)]`, route from the `Routes` class.
- **Every class in Application is sealed** (architecture test).
- **Only aggregate roots get a `DbSet`**, and every entity gets an `IEntityTypeConfiguration` in `Data/Config`.
- **No secrets in source**: appsettings hold placeholders, real values go in Key Vault / user secrets.

## References

- [references/structure.md](references/structure.md): full file trees (base, integration, microservice, wrapper) and naming conventions
- [references/project-references.md](references/project-references.md): what references what, and why
- [references/nuget-packages.md](references/nuget-packages.md): packages and versions per project
- [references/coding-standards.md](references/coding-standards.md): per-layer rules with code examples (entity, command, validator, spec, handler, query, endpoint, routes, errors, events, mappings)
- [references/infrastructure-data.md](references/infrastructure-data.md): DbContext, `Data/` folder, views, SQL scripts, seed data, migrations, repositories
- [references/optional-components.md](references/optional-components.md): integrations, microservices, `-External`, RabbitMQ, GraphQL wrapper, identity providers, appsettings

## Known, accepted warnings

- SharedKernel and Stateless produce nullable warnings (CS86xx).
- `NU1902` on `Microsoft.Identity.Web 3.8.3` and `MimeKit 4.7.1`: these are the versions the standard uses. Suggest upgrading them to the user; don't do it silently.

## Maintaining the skill

`templates/` holds the code with tokens (`__SOLUTION__`, `__X__`, `__XID__`, `__ENTITY__`, `__RESOURCE__`, ...). `scripts/scaffold.ps1` copies a template folder, replaces the tokens in paths and contents, adds projects to the `.sln`, and inserts lines at `// <scaffold:...>` markers. To change what gets generated, edit the template, then run a `-Mode new` + `integration` + `aggregate` sample, check that `dotnet build` and `dotnet test` pass, and **start the base host and the integration host** in Development: the tests don't start a host, so they miss dependency-injection errors.
