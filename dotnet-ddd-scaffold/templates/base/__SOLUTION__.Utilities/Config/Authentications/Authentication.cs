namespace __SOLUTION__.Utilities.Config.Authentications;

public class Authentication
{
    public const string SectionName = nameof(Authentication);

    public Facebook Facebook { get; set; } = new();
    public Google Google { get; set; } = new();
    public Zoom Zoom { get; set; } = new();
    public MSTeams MSTeams { get; set; } = new();
    public AzureAd AzureAd { get; set; } = new();
}