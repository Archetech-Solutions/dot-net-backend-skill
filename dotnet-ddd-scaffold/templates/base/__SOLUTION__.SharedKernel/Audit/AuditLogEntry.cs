namespace __SOLUTION__.SharedKernel.Audit;

public class AuditLogEntry
{
    public long Id { get; set; }
    public string EntityName { get; }
    public string ActionType { get; }
    public string Username { get; }
    public DateTime TimeStamp { get; }
    public string CorrelationId { get; }
    public string EntityId { get; }
    public string KeyValues { get; }
    public string? OldValues { get; }
    public string? NewValues { get; }
    public virtual List<ChangedProperty> Changes { get; }

    protected AuditLogEntry() { }

    public AuditLogEntry(string entityName,
        string actionType,
        string username,
        DateTime timeStamp,
        string correlationId,
        string entityId,
        string keyValues,
        string oldValues,
        string newValues,
        List<ChangedProperty> changes)
    {
        EntityName = entityName;
        ActionType = actionType;
        Username = username;
        TimeStamp = timeStamp;
        CorrelationId = correlationId;
        EntityId = entityId;
        KeyValues = keyValues;
        OldValues = oldValues;
        NewValues = newValues;
        Changes = changes;
    }
}