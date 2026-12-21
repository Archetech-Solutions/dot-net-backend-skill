using __SOLUTION__.Application.__X__.AuditLogEntries;
using __SOLUTION__.Infrastructure.__X__.Data.Models.AuditLogEntry;
using System.Text.Json;

namespace __SOLUTION__.Application.__X__;

public static partial class Mappings
{
    public static class AuditLogEntries
    {
        public static List<AuditLogEntryRecord> Convert(List<AuditLogEntryFull> data)
        {
            var groups = data.GroupBy(x => x.Id);
            var result = new List<AuditLogEntryRecord>();
            foreach (var group in groups)
            {
                var auditLogEntryData = group.First();

                var convertedChanges = JsonSerializer.Deserialize<List<TrackChangeValueRecord>>(auditLogEntryData.Changes);

                var changes = convertedChanges?.Select(x => new ChangeRecord(x.Property, x.OldValue,
                    x.NewValue,
                    x.OldValue != x.NewValue
                )).ToList();

                var changedValues = changes.Where(x => x.IsChanged).Select(x => new TrackChangeValueRecord(x.Property, x.OldValue,x.NewValue)).ToList();
                var unChangedValues = changes.Where(x => !x.IsChanged).Select(x => new TrackChangeValueRecord(x.Property, x.OldValue, x.NewValue)).ToList();


                var auditLogEntryRecord = new AuditLogEntryRecord(
                    auditLogEntryData.Id,
                    auditLogEntryData.EntityName,
                    auditLogEntryData.ActionType,
                    auditLogEntryData.Username,
                    auditLogEntryData.CorrelationId,
                    auditLogEntryData.EntityId,
                    new KeyValueRecord(auditLogEntryData.KeyValues.ToString()),
                    changes,
                    changedValues,
                    unChangedValues,
                    DateTimeOffset.Now
                );
                result.Add(auditLogEntryRecord);
            }
            return result;
        }
    }
}
