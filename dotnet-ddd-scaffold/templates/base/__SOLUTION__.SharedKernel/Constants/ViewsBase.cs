using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.SharedKernel.Constants;

public class ViewsBase : IMigrationScript
{
    public static string Domain { get; set; } = string.Empty;
    public static string Type { get; set; } = "Views";
}