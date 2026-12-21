using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.SharedKernel.Constants;

public class SeedDataBase : IMigrationScript
{
    public static string Domain { get; set; } = "Scripts";
    public static string Type { get; set; } = "MasterSeedData";
}