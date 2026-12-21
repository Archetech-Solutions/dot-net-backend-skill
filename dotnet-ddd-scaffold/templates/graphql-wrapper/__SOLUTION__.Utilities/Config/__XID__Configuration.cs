namespace __SOLUTION__.Utilities.Config;

// Values come from appsettings / Key Vault. Never commit real credentials.
public class __XID__Configuration
{
    public const string SectionName = "__XID__";

    public string BaseUrl { get; set; } = string.Empty;
    public string GraphQlEndpoint { get; set; } = "graphql";
    public string ClientId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
