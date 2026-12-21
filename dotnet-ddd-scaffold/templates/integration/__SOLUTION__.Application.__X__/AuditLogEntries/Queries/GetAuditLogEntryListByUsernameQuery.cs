using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByUsernameQuery : QueryBase<GetAuditLogEntryListByUsernameQueryResponse>
{
    public string Username { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByUsernameQuery Create(string username)
        => new GetAuditLogEntryListByUsernameQuery { Username = username };
}
