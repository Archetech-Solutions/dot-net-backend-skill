using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryByIdQuery : QueryBase<GetAuditLogEntryByIdQueryResponse>
{
    public long Id { get; private set; }

    public static GetAuditLogEntryByIdQuery Create(long id)
        => new GetAuditLogEntryByIdQuery  { Id = id };
}
