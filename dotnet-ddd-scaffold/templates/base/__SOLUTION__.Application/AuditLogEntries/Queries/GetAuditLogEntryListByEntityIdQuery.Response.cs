namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityIdQueryResponse
{
    public List<AuditLogEntryRecord> AuditLogEntries { get; set; } = [];
}
