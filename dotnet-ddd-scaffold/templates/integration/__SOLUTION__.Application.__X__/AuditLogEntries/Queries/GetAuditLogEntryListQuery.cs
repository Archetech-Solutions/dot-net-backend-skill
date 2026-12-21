using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListQuery : QueryBase<GetAuditLogEntryListQueryResponse>
{
    public static GetAuditLogEntryListQuery Create()
        => new GetAuditLogEntryListQuery { };
}
