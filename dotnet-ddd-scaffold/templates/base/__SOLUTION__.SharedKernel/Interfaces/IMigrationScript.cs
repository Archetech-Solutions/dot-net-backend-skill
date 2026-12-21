namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IMigrationScript
{
    public static virtual string Type { get; set; } = string.Empty;
    public static virtual string Domain { get; set; } = string.Empty;
}