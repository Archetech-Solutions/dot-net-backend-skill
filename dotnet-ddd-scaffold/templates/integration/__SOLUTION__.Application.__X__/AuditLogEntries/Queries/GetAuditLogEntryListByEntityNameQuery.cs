using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityNameQuery : QueryBase<GetAuditLogEntryListByEntityNameQueryResponse>
{
    public string EntityName { get; set; } = string.Empty;

    public static GetAuditLogEntryListByEntityNameQuery Create(string entityName)
        => new GetAuditLogEntryListByEntityNameQuery { EntityName = entityName };
}
