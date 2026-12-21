using MediatR;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByEntityNameQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryListByEntityNameQuery, Result<GetAuditLogEntryListByEntityNameQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryListByEntityNameQueryResponse>> Handle(GetAuditLogEntryListByEntityNameQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntries = await _auditLogEntryRepository.GetByEntityNameAsync(request.EntityName, cancellationToken);

        var response = new GetAuditLogEntryListByEntityNameQueryResponse
        {
            AuditLogEntries = Mappings.AuditLogEntries.Convert(auditLogEntries)
        };

        return response;
    }
}
