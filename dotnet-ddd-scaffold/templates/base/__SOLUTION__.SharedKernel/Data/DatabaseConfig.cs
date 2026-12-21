namespace __SOLUTION__.SharedKernel.Data;

public class DatabaseConfig
{
    public string? ConnectionString { get; set; }
    public bool LogSqlCommands { get; set; } = false;
    public bool ShowSensitiveData { get; set; } = false;
}