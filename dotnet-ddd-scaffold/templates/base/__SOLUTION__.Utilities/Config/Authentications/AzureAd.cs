namespace __SOLUTION__.Utilities.Config.Authentications;

public class AzureAd
{
    public string Instance { get; set; } = string.Empty;
    public string Domain {  get; set; } = string.Empty;
    public string ClientId {  get; set; } = string.Empty;
    public string TenantId {  get; set; } = string.Empty;
    public string ClientSecret {  get; set; } = string.Empty;
    public List<string> ClientCertificates { get; set; } = [];
    public string CallbackPath {  get; set; } = string.Empty;
}