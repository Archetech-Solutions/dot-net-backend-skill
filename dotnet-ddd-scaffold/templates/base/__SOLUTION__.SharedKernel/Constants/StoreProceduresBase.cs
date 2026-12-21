using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.SharedKernel.Constants;

public class StoreProceduresBase : IMigrationScript
{
    public static string Domain { get; set; } = string.Empty;
    public static string Type { get; set; } = "StoredProcedures";
}