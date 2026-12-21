using Ardalis.GuardClauses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;

public class AzureAdIdentityProviderSettingsHelper
{
    private readonly AzureAdIdentityProviderSettings graphApiSettings;
    private const string AppSecret = "AppSecret";

    public AzureAdIdentityProviderSettingsHelper(IOptionsMonitor<AzureAdIdentityProviderConfig> azureGraphApiConfig, IConfiguration configuration)
    {
        var secret = configuration.GetSection(AppSecret).Value ?? string.Empty; //This comes from adding Key vault values to Configuration

        Guard.Against.NullOrEmpty(secret);
        Guard.Against.NullOrEmpty(azureGraphApiConfig.CurrentValue.TenantId);
        Guard.Against.NullOrEmpty(azureGraphApiConfig.CurrentValue.ClientId);
        Guard.Against.NullOrEmpty(azureGraphApiConfig.CurrentValue.AppPrincipleId);

        graphApiSettings = new AzureAdIdentityProviderSettings(azureGraphApiConfig.CurrentValue.TenantId, azureGraphApiConfig.CurrentValue.AppPrincipleId, azureGraphApiConfig.CurrentValue.ClientId, secret);
    }

    public AzureAdIdentityProviderSettings GetAzureAdIdentityProviderSettings() => graphApiSettings;
}
