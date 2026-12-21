using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByCorrelationIdQuery : QueryBase<GetAuditLogEntryListByCorrelationIdQueryResponse>
{
    public string CorrelationId { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByCorrelationIdQuery Create(string correlationId)
        => new GetAuditLogEntryListByCorrelationIdQuery { CorrelationId = correlationId };
}
