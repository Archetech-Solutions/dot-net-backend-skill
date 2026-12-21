namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByUsernameQueryResponse
{
    public List<AuditLogEntryRecord> AuditLogEntries { get; set; } = [];
}
