namespace __SOLUTION__.Infrastructure.__X__.Data.Models.AuditLogEntry;

public class AuditLogEntryFull
{
    public long Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string KeyValues { get; set; } = string.Empty;
    public string Changes { get; set; } = string.Empty;
    public DateTime TimeStamp { get; set; }
    public string NewValues { get; set; } = string.Empty;
    public string OldValues { get; set; } = string.Empty;
}
