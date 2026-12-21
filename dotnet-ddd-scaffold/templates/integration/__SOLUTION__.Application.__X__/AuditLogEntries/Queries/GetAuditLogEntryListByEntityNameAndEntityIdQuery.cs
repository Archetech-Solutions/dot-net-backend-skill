using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityNameAndEntityIdQuery : QueryBase<GetAuditLogEntryListByEntityNameAndEntityIdQueryResponse>
{
    public string EntityName { get; private set; } = string.Empty;
    public string EntityId { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByEntityNameAndEntityIdQuery Create(string entityName, string entityId)
        => new GetAuditLogEntryListByEntityNameAndEntityIdQuery { EntityName = entityName, EntityId = entityId };
}
