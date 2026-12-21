using MediatR;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByActionTypeQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryListByActionTypeQuery, Result<GetAuditLogEntryListByActionTypeQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryListByActionTypeQueryResponse>> Handle(GetAuditLogEntryListByActionTypeQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntries = await _auditLogEntryRepository.GetByActionTypeAsync(request.ActionType, cancellationToken);

        var response = new GetAuditLogEntryListByActionTypeQueryResponse
        {
            AuditLogEntries = Mappings.AuditLogEntries.Convert(auditLogEntries)
        };

        return response;
    }
}
