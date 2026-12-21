using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByActionTypeQuery : QueryBase<GetAuditLogEntryListByActionTypeQueryResponse>
{
    public string ActionType { get; private set; } = string.Empty;

    public static GetAuditLogEntryListByActionTypeQuery Create(string actionType)
        => new GetAuditLogEntryListByActionTypeQuery { ActionType = actionType };
}
