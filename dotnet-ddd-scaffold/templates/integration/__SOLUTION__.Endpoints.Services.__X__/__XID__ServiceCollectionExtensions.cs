using Ardalis.GuardClauses;
using Azure.Identity;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using __SOLUTION__.Application.Behaviors;
using __SOLUTION__.Endpoints.Services.Authentications;
using __SOLUTION__.Endpoints.Services.Correlation;
using __SOLUTION__.Endpoints.Services.Errors.ErrorPropertiesFactory;
using __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;
using __SOLUTION__.Infrastructure.IdentityProvider.AzureAd;
using __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;
using __SOLUTION__.SharedKernel.Data;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Utilities.Config;
using Scalar.AspNetCore;

namespace __SOLUTION__.Endpoints.Services.__X__;

public static class __XID__ServiceCollectionExtensions
{
    public static void Add__XID__ApplicationServices(this IServiceCollection services, WebApplicationBuilder builder)
    {
        services.Add__XID__MediatR()
                .Add__XID__Cors()
                .Add__XID__ApplicationContext()
                .Add__XID__CorrelationIdGeneratorManager()
                .Add__XID__Validators()
                .Add__XID__ProblemsFactory()
                .Add__XID__IdentityProvider(builder)
                .RegisterServices()
                .Add__XID__Authentication(builder);
    }

    public static void Add__XID__ConfigOptions(this IServiceCollection services, WebApplicationBuilder builder)
    {
        // Add all config options here
        services.Configure<DatabaseConfig>(builder.Configuration.GetSection(ConfigSections.Database));
        services.Configure<AuthenticationConfig>(builder.Configuration.GetSection(ConfigSections.Authentication));
        services.Configure<AzureSettings>(builder.Configuration);
        services.Configure<AzureAdIdentityProviderConfig>(builder.Configuration.GetSection(ConfigSections.Authentication));
        // <scaffold:config-options>
    }

    private static IServiceCollection Add__XID__AzureKeyVaultConfiguration(this WebApplicationBuilder builder)
    {
        var keyVaultUrl = builder.Configuration.GetSection("keyVaultUrl").Value;
        Guard.Against.NullOrEmpty(keyVaultUrl);

        var keyVaultUri = new Uri(keyVaultUrl);
        var credential = new DefaultAzureCredential();
        builder.Configuration.AddAzureKeyVault(keyVaultUri, credential);
        return builder.Services;
    }

    private static IServiceCollection Add__XID__IdentityProvider(this IServiceCollection services, WebApplicationBuilder builder)
    {
        var identityProvider = builder.Configuration.GetSection("identityProvider").Value;
        if (identityProvider == nameof(IdentityProvider.Azure))
        {
            // Only add the Azure Key Vault configuration provider in production - Developers should not have access to secrets in KeyVault
            builder.Add__XID__AzureKeyVaultConfiguration();
            builder.Services.AddAzureAdIdentityProviderServices();
        }
        else
        {
            builder.Services.AddSqliteIdentityProviderServices();
        }

        return builder.Services;
    }

    public static void Use__XID__SwaggerWithAuth(this WebApplication app)
    {
        var config = app.Services.GetService<IOptions<AuthenticationConfig>>()?.Value;
        Guard.Against.Null(config);

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.OAuthClientId(config.ClientId);
            c.OAuthUsePkce();
            c.OAuthScopeSeparator(" ");
        });
    }

    public static void Use__XID__ReDocWithAuth(this WebApplication app)
    {
        app.UseReDoc(options =>
        {
            options.SpecUrl("/swagger/v1/swagger.json");
            options.DocumentTitle = "__TITLE__";
            options.RoutePrefix = "api-documentation";
        });

    }

    public static void Use__XID__ScalarApiReferenceWithAuth(this WebApplication app)
    {
        var config = app.Services.GetService<IOptions<AuthenticationConfig>>()?.Value;
        Guard.Against.Null(config);

        app.MapScalarApiReference("scalar-api-play-ground", options =>
        {
            options.Layout = ScalarLayout.Modern;
            options.Title = "__TITLE__";
            options.DarkMode = true;
            options.ShowSidebar = true;
            options.HideDarkModeToggle = false;
            options.Theme = ScalarTheme.BluePlanet;
            options.OpenApiRoutePattern = "/swagger/v1/swagger.json";
            options.OperationSorter = OperationSorter.Alpha;
            options.WithTestRequestButton(true);

            options.AddOAuth2Authentication("oauth2", c =>
            {
                c.Flows = new ScalarFlows
                {
                    AuthorizationCode = new AuthorizationCodeFlow
                    {
                        AuthorizationUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/authorize").ToString(),
                        TokenUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/token").ToString(),
                        RefreshUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/authorize").ToString(),
                        ClientId = config.ClientId,
                        SelectedScopes = [$"{config.Scope}"],
                    }
                };
            });

        });

    }

    private static void Add__XID__Authentication(this IServiceCollection services, WebApplicationBuilder builder)
    {
        var config = services.BuildServiceProvider().GetRequiredService<IOptions<AuthenticationConfig>>().Value;
        Guard.Against.Null(config);
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(builder.Configuration, ConfigSections.Authentication);

        services.AddAuthorization(options =>
        {
            options.AddPolicy("__KEBAB__-api", policy =>
                policy.RequireClaim(config.ScopeClaimIdentifier, config.ScopeClaim));
        });
    }

    public static IServiceCollection Add__XID__MediatR(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblyContaining<Application.__X__.AssemblyReference>();
            config.RegisterServicesFromAssemblyContaining<Infrastructure.__X__.AssemblyReference>();
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingPipelineBehavior<,>), ServiceLifetime.Scoped);
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>), ServiceLifetime.Scoped);
        });

        return services;
    }

    private static IServiceCollection Add__XID__Cors(this IServiceCollection services)
    {
        services.AddCors(options => options.AddPolicy("AllowOrigin", policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader())
        );
        return services;
    }

    private static IServiceCollection Add__XID__ApplicationContext(this IServiceCollection services)
    {
        services.AddScoped<IApplicationContext, ApplicationContext>();
        return services;
    }

    private static IServiceCollection Add__XID__CorrelationIdGeneratorManager(this IServiceCollection services)
    {
        services.AddScoped<ICorrelationIdGenerator, CorrelationIdGenerator>();
        return services;
    }

    private static IServiceCollection Add__XID__Validators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(Core.AssemblyReference).Assembly);
        services.AddValidatorsFromAssembly(typeof(Core.__X__.AssemblyReference).Assembly);
        services.AddValidatorsFromAssembly(typeof(Application.AssemblyReference).Assembly);
        services.AddValidatorsFromAssembly(typeof(Application.__X__.AssemblyReference).Assembly);

        return services;
    }

    private static IServiceCollection Add__XID__ProblemsFactory(this IServiceCollection services)
    {
        services.AddSingleton<ProblemDetailsFactory, DefaultProblemDetailsFactory>();
        return services;
    }

    public static IServiceCollection Add__XID__SwaggerGenWithAuth(this IServiceCollection services)
    {
        var config = services.BuildServiceProvider().GetRequiredService<IOptions<AuthenticationConfig>>().Value;
        Guard.Against.Null(config);

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "__TITLE__", Version = "v1" });
            c.EnableAnnotations();

            // Add authentication to Swagger
            c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/authorize"),
                        TokenUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/token"),
                        Scopes = new Dictionary<string, string>
                        {
                            { $"{config.Scope}", "scp" },
                        },
                        RefreshUrl = new Uri($"{config.Instance}/{config.TenantId}/oauth2/v2.0/authorize"),
                    },
                },
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" }
                    },
                    [config.Scope]
                }
            });
        });
        return services;
    }

    private static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        // <scaffold:register-services>

        return services;
    }
}
