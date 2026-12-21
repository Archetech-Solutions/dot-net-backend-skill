namespace __APP__.__ENTITIES__;

// Query responses never expose domain entities: they return records.
public sealed record __ENTITY__Record(long Id, Guid GuidId, string Name, bool IsActive);
