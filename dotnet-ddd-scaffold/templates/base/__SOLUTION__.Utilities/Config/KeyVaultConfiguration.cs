namespace __SOLUTION__.Utilities.Config;

public class KeyVaultConfiguration
{
    public const string SectionName = nameof(KeyVaultConfiguration);
    public string KeyVaultURL { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string UseKeyVault {  get; set; } = string.Empty;
    public string ConnectionStringName {  get; set; } = string.Empty;
}