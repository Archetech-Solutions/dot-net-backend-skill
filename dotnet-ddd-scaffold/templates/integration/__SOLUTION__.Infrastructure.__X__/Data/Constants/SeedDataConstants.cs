using __SOLUTION__.SharedKernel.Constants;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.__X__.Data.Constants;

public static partial class MigrationConstants
{
    public static class MasterSeedData
    {
        public class Scripts : SeedDataBase, IMigrationScript
        {
            public new static string Domain { get; set; } = "Scripts";

            public static readonly string Users = "UserSeedData";
        }
    }
}
