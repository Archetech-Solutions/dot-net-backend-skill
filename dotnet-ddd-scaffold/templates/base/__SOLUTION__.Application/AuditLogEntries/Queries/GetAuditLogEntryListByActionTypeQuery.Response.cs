namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByActionTypeQueryResponse
{
    public List<AuditLogEntryRecord> AuditLogEntries { get; set; } = [];
}
