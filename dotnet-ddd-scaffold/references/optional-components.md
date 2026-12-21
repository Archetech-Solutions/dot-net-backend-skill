# Integrations, microservices and add-ons

Add these **only when the user asks**. Every mode runs against an existing solution (`-Path` = solution folder) and never overwrites a file.

## Integration (`-Mode integration -Name <I> [-Id <Id>] [-External]`)

Use one for each external system or bounded context with its own database (`Inventory`, `Payroll`, `Documents`, ...).

It creates Core.<I>, Application.<I>, Infrastructure.<I>, Endpoints.Services.<I> and Api.<I>, plus `<Solution>.Endpoints.Services` the first time. It also:
- adds `I<Id>Repository<T>` / `I<Id>ReadRepository<T>` to `SharedKernel/Interfaces/Repositories`;
- adds a `<Id>ConnectionString` property to `DatabaseConfig` and a key to the host appsettings;
- wires DI: `services.Add<Id>...()` in `<Id>ServiceCollectionExtensions` (Infrastructure and Endpoints.Services);
- reuses the base identity providers, Users and Roles.

`-External` creates only Core/Application/Infrastructure, in the `Domain.External` / `Application.External` / `Infrastructure.External` folders. Use it for a library that another host consumes, with no API of its own. `-Mode aggregate` and `-Mode rabbitmq` need endpoints, so they refuse an `-External` target; write its entities by hand.

`-Id` is given once, when the integration is created. `-Mode aggregate` and `-Mode rabbitmq` read it back from the `-Target` integration.

An integration host registers handlers from `Application.<I>` only, not from the base `Application`, whose Users and AuditLogEntries handlers need the base repositories.

Next steps after creating one: add aggregates (`-Mode aggregate -Target <I>`), create the first migration for `<Id>DbContext`, and copy the architecture tests for the new assemblies.

## Microservice (`-Mode microservice -Name <M>`)

Same as an integration, but the host is `<Solution>.Api.Microservices.<M>` in the `Api.Microservices` folder. Use it when the piece must deploy and scale independently. It keeps its own database, appsettings, Swagger and Serilog, and it talks to other services over HTTP or RabbitMQ, never through project references to another service.

## RabbitMQ (`-Mode rabbitmq [-Target <I>]`)

Copies the reference `Infrastructure.Events.RabbitMQ` (the `RabbitMqBus : IEventBus` with `SendCommand`, `Publish`, `Subscribe`) into the `Events` folder. It references it from the host that uses it (`Api`, or `Endpoints.Services.<I>` with `-Target`), and registers it at the `// <scaffold:register-services>` and `// <scaffold:config-options>` markers.

Integration events and commands derive from the SharedKernel `IntegrationEventBase` types (`Event`, `Command`, `Message`). Handlers implement `IEventHandler<TEvent>`.

It also adds this placeholder section to the host's `appsettings.json`. Ask the user for the values, and keep the password in Key Vault or user secrets:

```json
"RabbitMQConfigurations": { "Host": "<rabbitmq-host>", "Port": 5672, "Username": "<rabbitmq-username>", "Password": "" }
```

## GraphQL wrapper (`-Mode graphql-wrapper -Name <I> -Id <Prefix> -Resource <Type> [-Plural <Types>]`)

Wraps an external GraphQL API as a REST integration named `<I>.Wrapper`. Run it again with another `-Resource` to add a type: the wrapper-level files are skipped and only the new resource is added.

| Layer | What goes there |
|---|---|
| Core.<I>.Wrapper/<Type>/ | `GraphQls.<Type>` (verbatim query/mutation strings in `Queries`/`Mutations`), `QueryVariables` (private setters + `Create`), `MutationVariables` (`Bases/`, `Variables/`, wrapper class), `Records/` (`<Type>ApiResponseRecord<TData>(TData? Data)` envelope, Queries/Mutations data records), `Commands/` (`CommandBase<long>` + validator), `Extensions/` (command → variable), `Errors/` |
| Core.<I>.Wrapper/Commands/GraphQlCommand.cs | POST body `{ query, variables, operationName }` |
| Infrastructure.<I>.Wrapper | `I<Prefix><Type>ApiExternalService` + implementation. Primary ctor `(HttpClient, IOptionsMonitor<<Prefix>WrapperConfiguration>, ILogger<>)`. Queries: GET `?query=&variables=` after collapsing whitespace. Mutations: POST `GraphQlCommand<T>`. Both go through `HttpClientExtension.GetResponseWithErrorResponseMessageFromHttpCall`, and every call returns `(response, errorResponse, statusCode)` |
| Infrastructure DI | `<Prefix>WrapperGraphQlServiceCollectionExtensions`: one typed `HttpClient` per resource, base address and Basic auth from config |
| Application.<I>.Wrapper/<Types>/ | sealed handlers that turn non-OK responses into `Errors.<Type>.*`; records, mappings, queries |
| Endpoints.Services.<I>.Wrapper/Controllers/<Types>/ | `Get<Type>ById`, `Create<Type>`; route `$"{ApiPrefix}/graph-ql/<type-kebab>"` |
| Utilities/Config/<Prefix>WrapperConfiguration.cs | `BaseUrl`, `GraphQlEndpoint`, `ClientId`, `Username`, `Password` (section `<Prefix>Wrapper` in the host appsettings) |

After generating, replace the sample `id`/`name` fields in `GraphQls.<Type>` and in the records with the real schema. Property names must match the GraphQL field names (camelCase via `JsonOptions`).

A GraphQL *database* integration (one that reads tables or views through EF) is an ordinary `-Mode integration -Name Catalog.GraphQL`.

## Identity providers (always present)

`IIdentityProvider` (Infrastructure) has two implementations:
- **AzureAd** uses Microsoft Graph with the `Authentication` section and the app secret from Key Vault (secret name `AppSecret`). Use it in UAT, PreProd and Production.
- **Sqlite** is a local mock database seeded with roles and one user (`-AdminEmail`). Use it in Development and in integration tests.

The host picks one from configuration (`identityProvider`: `Azure` | `Sqlite`). Development appsettings select Sqlite, the other environments select Azure.

## Configuration and secrets

- `appsettings.json` and `.Development/.UAT/.PreProd/.Production.json` share one layout: `Authentication` (AzureAd), `Database`, `Serilog` (with a filter on `SourceContext` starting with the solution name), `ApplicationInsights`, `KeyVault`, `enableSwagger`, `identityProvider`.
- Templates contain placeholders only (`<tenant-id>`, `<client-id>`, `https://<your-key-vault>.vault.azure.net/`). Put real values in Key Vault or `dotnet user-secrets` (each host has its own `UserSecretsId`).
- When `identityProvider` is `Azure`, the host loads Key Vault (`keyVaultUrl`) into configuration at startup with `DefaultAzureCredential`, and stops if it can't. In Key Vault, write nested keys with `--`: `Database--ConnectionString`, `RabbitMQConfigurations--Password`.
- Never commit connection strings, secrets or tenant IDs.
