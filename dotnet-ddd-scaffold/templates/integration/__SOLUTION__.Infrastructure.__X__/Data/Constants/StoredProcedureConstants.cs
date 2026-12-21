using __SOLUTION__.SharedKernel.Constants;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.__X__.Data.Constants;

public static partial class StoredProcedureConstants
{
    public static class StoreProcedures
    {
        public class Reference : StoreProceduresBase, IMigrationScript
        {
            public new static string Domain { get; set; } = "Reference";
            public static readonly string FindReferencingTablesByTableAndId = "FindReferencingTablesByTableAndId";
        }
    }
}
