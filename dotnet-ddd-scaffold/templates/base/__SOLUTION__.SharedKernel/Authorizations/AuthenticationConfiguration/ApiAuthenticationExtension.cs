using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace __SOLUTION__.SharedKernel.Authorizations.AuthenticationConfiguration;

public static class ApiAuthenticationExtension
{
    public static IServiceCollection AddDefaultServiceAuthentication(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;
        var identitySection = configuration.GetSection("Identity");

        if (!identitySection.Exists())
        {
            // No identity section, so no authentication
            return services;
        }
        // prevent from mapping "sub" claim to name identifier.
        JsonWebTokenHandler.DefaultInboundClaimTypeMap.Remove("sub");

        services.AddAuthentication().AddJwtBearer(options =>
        {
            var identityUrl = identitySection["Url"];
            var audience = identitySection["Audience"];

            options.Authority = identityUrl;
            options.RequireHttpsMetadata = false;
            options.Audience = audience;



            options.TokenValidationParameters.ValidIssuers = [identityUrl];

            options.TokenValidationParameters.ValidateAudience = false;
        });

        services.AddAuthorization();

        return services;
    }
}