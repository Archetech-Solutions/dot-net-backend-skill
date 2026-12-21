namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;

public class AzureAdIdentityProviderConfig
{
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string AppPrincipleId { get; set; } = string.Empty;

    public AzureAdIdentityProviderConfig() { }

    public AzureAdIdentityProviderConfig(string azureTenantId, string appPrincipleId, string appClientId) : base()
    {
        TenantId = azureTenantId;
        ClientId = appClientId;
        AppPrincipleId = appPrincipleId;
    }
}
