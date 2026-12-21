# Project references

Every csproj targets `net8.0` with `ImplicitUsings` and `Nullable` enabled. Every non-test project adds:

```xml
<ItemGroup>
  <AssemblyAttribute Include="System.Runtime.CompilerServices.InternalsVisibleTo">
    <_Parameter1><Solution>.Tests</_Parameter1>
  </AssemblyAttribute>
</ItemGroup>
```

## Base solution

| Project | References |
|---|---|
| `Utilities` | (none) |
| `Stateless` | (none) |
| `SharedKernel` | Utilities |
| `Core` | SharedKernel, Stateless, Utilities |
| `Infrastructure` | Core, SharedKernel, Stateless, Utilities |
| `Application` | Core, Infrastructure, SharedKernel, Stateless, Utilities |
| `Infrastructure.IdentityProvider.AzureAd` | Core, Infrastructure |
| `Infrastructure.IdentityProvider.Sqlite` | Infrastructure |
| `Api` | Application, Core, Infrastructure, IdentityProvider.AzureAd, IdentityProvider.Sqlite, SharedKernel, Stateless, Utilities |
| `Tests` | Api, Application, Core, Infrastructure, SharedKernel, Utilities |
| `Integration.Tests` | Api, IdentityProvider.AzureAd, IdentityProvider.Sqlite |

## Integration `<I>` / microservice

| Project | References |
|---|---|
| `Core.<I>` | Core |
| `Infrastructure.<I>` | Core.<I>, Core, Infrastructure, SharedKernel, Stateless, Utilities |
| `Application.<I>` | Application, Core.<I>, Core, Infrastructure.<I>, Infrastructure |
| `Endpoints.Services` (shared, once) | SharedKernel, Stateless, Utilities |
| `Endpoints.Services.<I>` | Application.<I>, Application, Core.<I>, Core, Endpoints.Services, IdentityProvider.AzureAd, IdentityProvider.Sqlite, Infrastructure.<I>, Infrastructure |
| `Api.<I>` / `Api.Microservices.<M>` | Application.<I>, Application, Core.<I>, Core, Endpoints.Services.<I>, Endpoints.Services, IdentityProvider.AzureAd, IdentityProvider.Sqlite, Infrastructure.<I>, Infrastructure, Stateless |
| `Infrastructure.Events.RabbitMQ` | Infrastructure, SharedKernel, Utilities. It is referenced by the host that uses it (`Api` or `Endpoints.Services.<I>`) |

## Direction rules

```
             Utilities ◄── SharedKernel ◄──┐
             Stateless ◄───────────────────┤
                                           │
          Core.<I> ──► Core ───────────────┘
              ▲          ▲
Infrastructure.<I> ──► Infrastructure ◄── IdentityProvider.AzureAd / .Sqlite
              ▲          ▲
 Application.<I> ──► Application
              ▲          ▲
Endpoints.Services.<I> ──► Endpoints.Services
              ▲
      Api.<I> / Api.Microservices.<M>          Api (base host: endpoints live inside it)
```

- **Core** knows nothing about EF Core, HTTP or MediatR handlers. It holds entities, commands, validators, specifications, errors, events and pure domain services.
- **Infrastructure** implements persistence and external calls. Repository and external-service interfaces that handlers need sit in Infrastructure (`Data/Interfaces`, `Interfaces/ExternalServices`) or SharedKernel (`Interfaces/Repositories`).
- **Application** orchestrates: handlers resolve repositories and external services through interfaces. In this house style Application references Infrastructure, so view repositories (`IUserRepository`, `IAuditLogEntryRepository`) can be injected directly.
- **Endpoints/Api** talk to Application only through `IMediator`. They never inject repositories.
- **Integrations never reference each other.** Shared needs go down into SharedKernel or Utilities.
- `Tests` reference what they test. Integration tests reference the host and the identity providers.

## Enforced by `<Solution>.Tests/Architecture/ArchitectureTests.cs` (NetArchTest)

| Test | Rule |
|---|---|
| `Domain_Should_Not_HaveDependencyOnOtherProjects` | Core does not use Application, Infrastructure or Api |
| `Application_Should_Not_HaveDependencyOnOtherProjects` | Application does not use Api, nor depend on Infrastructure as a whole |
| `Handlers_Should_HaveDependencyOnDomain` | every `*CommandHandler` uses Core |
| `Controllers_Should_HaveDependencyOnMediatR` | every `ControllerBase` uses MediatR |
| `Controllers_Should_NotHaveDirectReferenceToRepositories` | endpoints do not touch repositories |
| `Application_Should_OnlyHaveSealedClasses` | every class in Application is `sealed` (records, handlers, responses, `AssemblyReference`) |
| `Infrastructure_Should_Not_HaveDependencyOnOtherProjects` | Infrastructure does not use Application or Api |

When you add an integration, copy these tests for its assemblies in `Tests/Architecture/`.

## Adding a reference by hand

```powershell
dotnet add <From>\<From>.csproj reference <To>\<To>.csproj
```

Before adding a reference, check it against the table. A reference that points outward, such as Core → Infrastructure or one integration → another, is a design error to fix in the design, not by adding the reference.
