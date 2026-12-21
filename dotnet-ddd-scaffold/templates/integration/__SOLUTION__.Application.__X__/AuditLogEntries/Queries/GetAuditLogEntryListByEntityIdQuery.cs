using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityIdQuery : QueryBase<GetAuditLogEntryListByEntityIdQueryResponse>
{
    public string EntityId { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByEntityIdQuery Create(string entityId)
        => new GetAuditLogEntryListByEntityIdQuery
        {
            EntityId = entityId
        };
}
