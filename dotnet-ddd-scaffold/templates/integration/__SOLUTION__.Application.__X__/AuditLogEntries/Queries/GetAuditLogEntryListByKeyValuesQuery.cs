using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByKeyValuesQuery : QueryBase<GetAuditLogEntryListByKeyValuesQueryResponse>
{
    public string KeyValues { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByKeyValuesQuery Create(string keyValues)
        => new GetAuditLogEntryListByKeyValuesQuery { KeyValues = keyValues };
}
