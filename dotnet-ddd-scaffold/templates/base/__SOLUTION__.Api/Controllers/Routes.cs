using __SOLUTION__.Api.Controllers;

namespace __SOLUTION__.Api.Controllers;

public class Routes : BaseRoutes
{
    private const string AuditTrail = "audit-trail";
    private const string Auth = "auth";


    public const string AuditLogEntries = $"{ApiPrefix}/{AuditTrail}/log-entries";

    public const string Users = $"{ApiPrefix}/{Auth}/users";
}
