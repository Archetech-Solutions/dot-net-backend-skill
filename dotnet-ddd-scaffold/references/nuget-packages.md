# NuGet packages per project

The generated csproj files carry exactly these versions. A package goes in the lowest project that needs it, and the projects above get it transitively. Don't repeat a package higher up unless this list does.

## Utilities, Stateless, Core, Core.<I>, Infrastructure.<I>, Application.<I>, Endpoints.Services.<I>
No packages. Everything comes through references: Core gets MediatR, FluentValidation and Ardalis from SharedKernel.

`Stateless` has only its `.resx` `EmbeddedResource Update` items.

## SharedKernel

| Package | Version |
|---|---|
| Ardalis.GuardClauses | 4.5.0 |
| Ardalis.Specification | 8.0.0 |
| Duende.IdentityServer / .AspNetIdentity / .EntityFramework | 7.0.8 |
| FluentValidation | 11.9.0 |
| MediatR | 12.2.0 |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 |
| Microsoft.Extensions.Caching.Memory | 9.0.0 |
| Microsoft.Extensions.Logging | 8.0.0 |
| MimeKit | 4.7.1 |
| SkiaSharp | 2.88.6 |
| Syncfusion.DocIO / DocIORenderer / PDF.OCR / Presentation / PresentationRenderer / XlsIO / XlsIORenderer .Net.Core | 20.2.0.36 |
| System.ComponentModel.Annotations | 5.0.0 |
| System.ComponentModel.Primitives | 4.3.0 |
| System.Drawing.Common | 9.0.0 |
| Twilio | 7.7.0 |

## Application

| Package | Version |
|---|---|
| Microsoft.AspNetCore.Authorization | 8.0.4 |
| Microsoft.Extensions.Logging | 8.0.0 |

## Infrastructure

| Package | Version |
|---|---|
| Ardalis.Specification.EntityFrameworkCore | 8.0.0 |
| Azure.Identity | 1.13.2 |
| Microsoft.AspNetCore.Http.Abstractions | 2.2.0 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.3 |
| Microsoft.EntityFrameworkCore.Proxies | 8.0.4 |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.4 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.4 (`PrivateAssets=all`) |
| Microsoft.Extensions.Hosting.Abstractions | 8.0.1 |
| Microsoft.Extensions.Http | 8.0.0 |
| Microsoft.Extensions.Logging / .Logging.Console | 8.0.0 |
| System.Formats.Asn1 | 8.0.1 |
| System.Net.Http | 4.3.4 |
| System.Text.Json | 8.0.5 |

It also has `<EmbeddedResource Include="Data\**\*.sql" />` (migration scripts are read from the assembly) and `<Folder Include="Data\..." />` entries for the Data tree. `Infrastructure.<I>` has the same items.

## Infrastructure.IdentityProvider.AzureAd

| Package | Version |
|---|---|
| Azure.Identity | 1.13.2 |
| Microsoft.Extensions.Configuration.Binder / .Json / .UserSecrets | 8.0.0 |
| Microsoft.Graph | 5.76.0 |

## Infrastructure.IdentityProvider.Sqlite

| Package | Version |
|---|---|
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.4 |

## Api (web, `Microsoft.NET.Sdk.Web`) and Endpoints.Services (shared)

The web set:

| Package | Version |
|---|---|
| Azure.Extensions.AspNetCore.Configuration.Secrets | 1.4.0 |
| Azure.Identity | 1.13.2 |
| FluentValidation.DependencyInjectionExtensions | 11.11.0 |
| Microsoft.ApplicationInsights.AspNetCore | 2.22.0 |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 |
| Microsoft.AspNetCore.OpenApi | 8.0.11 |
| Microsoft.Identity.Web | 3.8.3 |
| Scalar.AspNetCore | 2.2.0 |
| Serilog.AspNetCore | 8.0.3 |
| Serilog.Expressions | 5.0.0 |
| Serilog.Extensions.Logging | 8.0.0 |
| Serilog.Sinks.ApplicationInsights | 4.0.0 |
| Serilog.Sinks.Console / .File | 6.0.0 |
| Swashbuckle.AspNetCore / .Annotations / .ReDoc | 8.1.1 |
| Microsoft.EntityFrameworkCore.Design | 8.0.0 (`PrivateAssets=all`) |

`Api` also has `Microsoft.Extensions.Caching.Memory 9.0.0`, `System.Text.Json 9.0.0` and `<UserSecretsId>` (a new GUID per project).

## Api.<I> / Api.Microservices.<M> (thin hosts)

| Package | Version |
|---|---|
| Microsoft.Extensions.Caching.Memory | 9.0.0 |
| Swashbuckle.AspNetCore / .Annotations | 8.1.1 |
| System.Text.Json | 9.0.0 |
| Microsoft.EntityFrameworkCore.Design | 8.0.0 (`PrivateAssets=all`) |

The rest arrives through `Endpoints.Services`.

## Tests

| Package | Version |
|---|---|
| Microsoft.NET.Test.Sdk | 17.11.1 |
| MSTest.TestAdapter / MSTest.TestFramework | 3.6.0 |
| coverlet.collector | 6.0.2 |
| Moq | 4.20.72 |
| NetArchTest.Rules | 1.3.2 |

## Integration.Tests

Test packages (above, without Moq and NetArchTest), plus:

| Package | Version |
|---|---|
| Azure.Extensions.AspNetCore.Configuration.Secrets | 1.4.0 |
| Azure.Identity | 1.13.2 |
| Microsoft.Extensions.Configuration.Json | 8.0.0 |

`appsettings.json` is copied to the output (`PreserveNewest`).

## Infrastructure.Events.RabbitMQ (only on request)

| Package | Version |
|---|---|
| MediatR.Extensions.Microsoft.DependencyInjection | 11.0.0 |
| Microsoft.Extensions.DependencyInjection | 8.0.1 |
| Newtonsoft.Json | 13.0.3 |
| RabbitMQ.Client | 6.8.1 |
| RabbitMQ.Client.Core.DependencyInjection | 5.0.0 |

## Adding a package

```powershell
dotnet add <Project>\<Project>.csproj package <Package> --version <x.y.z>
```

Put it in the lowest layer that uses it, and match the version family already in the solution (EF Core 8.0.x, Microsoft.Extensions 8.0.x). Never put a package into Core directly.

Known advisories: `Microsoft.Identity.Web 3.8.3` and `MimeKit 4.7.1` raise `NU1902`. Offer to upgrade them when generating, but keep these versions unless the user agrees.
