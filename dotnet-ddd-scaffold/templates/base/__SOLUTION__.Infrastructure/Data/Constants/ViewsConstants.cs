using __SOLUTION__.SharedKernel.Constants;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.Data.Constants;

public static partial class MigrationConstants
{
    public static class Views
    {
        public class AuditLogEntry : ViewsBase, IMigrationScript
        {
            public new static string Domain { get; set; } = "AuditLogEntry";
            public static readonly string AuditLogEntryFull = "Audit_Log_Entry_Full";
        }        

        public class User : ViewsBase, IMigrationScript
        {
            public new static string Domain { get; set; } = "User";
            public static readonly string UserIncludeRole = "User_IncludeRole";
        }
    }
}
