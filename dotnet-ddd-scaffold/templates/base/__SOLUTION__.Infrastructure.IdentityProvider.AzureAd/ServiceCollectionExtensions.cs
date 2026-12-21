using Microsoft.Extensions.DependencyInjection;
using __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;
using __SOLUTION__.Infrastructure.IdentityProvider;

namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd;

public static class ServiceCollectionExtensions
{
    public static void AddAzureAdIdentityProviderServices(this IServiceCollection services)
    {
        services.AddIdentityProvider();
    }
    private static IServiceCollection AddIdentityProvider(this IServiceCollection services)
    {
        services.AddScoped<IIdentityProvider, AzureAdIdentityProvider>();

        services.AddSingleton<AzureAdIdentityProviderSettingsHelper>();
        var helper = services.BuildServiceProvider().GetRequiredService<AzureAdIdentityProviderSettingsHelper>();
        services.AddSingleton(helper.GetAzureAdIdentityProviderSettings());

        return services;
    }
}
