using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryByIdQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryByIdQuery, Result<GetAuditLogEntryByIdQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryByIdQueryResponse>> Handle(GetAuditLogEntryByIdQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntry = await _auditLogEntryRepository.GetByIdAsync(request.Id, cancellationToken);

        Guard.Against.Null(auditLogEntry);

        var response = new GetAuditLogEntryByIdQueryResponse()
        {
            AuditLogEntry = Mappings.AuditLogEntries.Convert(auditLogEntry).First()
        };

        return response;
    }
}
