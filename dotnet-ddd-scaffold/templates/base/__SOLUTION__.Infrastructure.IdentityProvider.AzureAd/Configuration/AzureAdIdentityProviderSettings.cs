namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;

public class AzureAdIdentityProviderSettings
{
    public string AzureTenantId { get; }
    public string AppClientId { get; }
    public string AppClientSecret { get; }
    public string AppPrincipleId { get; }

    public AzureAdIdentityProviderSettings(string azureTenantId, string appPrincipleId, string appClientId, string appClientSecret)
    {
        AzureTenantId = azureTenantId;
        AppClientId = appClientId;
        AppClientSecret = appClientSecret;
        AppPrincipleId = appPrincipleId;
    }
}
