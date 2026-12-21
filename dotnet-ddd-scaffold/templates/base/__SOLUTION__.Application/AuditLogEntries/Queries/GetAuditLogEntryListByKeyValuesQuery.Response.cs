namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByKeyValuesQueryResponse
{
    public List<AuditLogEntryRecord> AuditLogEntries { get; set; } = [];
}
