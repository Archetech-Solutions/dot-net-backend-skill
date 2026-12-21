namespace __SOLUTION__.Application.__X__.AuditLogEntries;

public sealed record AuditLogEntryRecord(long Id, string EntityName, string ActionType, string Username, string CorrelationId, string EntityId, KeyValueRecord KeyValues, List<ChangeRecord> Changes, List<TrackChangeValueRecord> ChangedValues, List<TrackChangeValueRecord> UnChangedValues, DateTimeOffset LatestEntryOn);

public sealed record KeyValueRecord(string Id);

public sealed record ChangeRecord(string Property, string OldValue, string NewValue, bool IsChanged);

public sealed record TrackChangeValueRecord(string Property, string OldValue, string NewValue);
