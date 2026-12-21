namespace __SOLUTION__.Endpoints.Services.Authentications;

public class AuthenticationConfig
{
    public string Authority { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
    public string ScopeClaimIdentifier { get; set; } = string.Empty;
    public string Scope => $"api://{ClientId}/{ScopeClaim}";
    public string ScopeClaim { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string AppPrincipleId { get; set; } = string.Empty;
}
