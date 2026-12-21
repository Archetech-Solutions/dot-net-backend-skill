namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByCorrelationIdQueryResponse
{
    public List<AuditLogEntryRecord> AuditLogEntries { get; set; } = [];
}
