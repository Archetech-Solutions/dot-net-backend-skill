using MediatR;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityNameAndEntityIdQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryListByEntityNameAndEntityIdQuery, Result<GetAuditLogEntryListByEntityNameAndEntityIdQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryListByEntityNameAndEntityIdQueryResponse>> Handle(GetAuditLogEntryListByEntityNameAndEntityIdQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntries = await _auditLogEntryRepository.GetByEntityNameAndEntityIdAsync(request.EntityName, request.EntityId,
                cancellationToken);

        var response = new GetAuditLogEntryListByEntityNameAndEntityIdQueryResponse
        {
            AuditLogEntries = Mappings.AuditLogEntries.Convert(auditLogEntries)
        };

        return response;
    }
}
