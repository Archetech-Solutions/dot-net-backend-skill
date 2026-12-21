using MediatR;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByCorrelationIdQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryListByCorrelationIdQuery, Result<GetAuditLogEntryListByCorrelationIdQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryListByCorrelationIdQueryResponse>> Handle(GetAuditLogEntryListByCorrelationIdQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntries = await _auditLogEntryRepository.GetByCorrelationIdAsync(request.CorrelationId, cancellationToken);

        var response = new GetAuditLogEntryListByCorrelationIdQueryResponse
        {
            AuditLogEntries = Mappings.AuditLogEntries.Convert(auditLogEntries)
        };

        return response;
    }
}
