using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using __SOLUTION__.SharedKernel.Audit;

namespace __SOLUTION__.SharedKernel.Data.Auditing;

public sealed class AuditEntry
{
    public long Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime TimeStamp { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string KeyValues { get; set; } = string.Empty;
    public string OldValues { get; set; } = string.Empty;
    public string NewValues { get; set; } = string.Empty;
    public List<ChangedProperty> Changes { get; set; } = new List<ChangedProperty>();
    public List<PropertyEntry> TempProperties { get; set; } = new List<PropertyEntry>();
    public List<PropertyEntry> AllProperties { get; set; } = new List<PropertyEntry>();

    public AuditLogEntry ToAuditLogEntry()
    {
        return new AuditLogEntry(
            entityName: EntityName,
            actionType: ActionType,
            username: Username,
            timeStamp: TimeStamp,
            correlationId: CorrelationId,
            entityId: EntityId,
            keyValues: KeyValues,
            oldValues: OldValues,
            newValues: JsonSerializer.Serialize(AllProperties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue)),
            changes: Changes
        );
    }
}