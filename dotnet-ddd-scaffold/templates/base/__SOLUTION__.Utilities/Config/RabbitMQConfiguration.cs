namespace __SOLUTION__.Utilities.Config;

public class RabbitMQConfiguration
{
    public const string SectionName = $"{nameof(RabbitMQConfiguration)}s";

    public string Host {  get; set; } = "localhost" ;
    public int Port { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}