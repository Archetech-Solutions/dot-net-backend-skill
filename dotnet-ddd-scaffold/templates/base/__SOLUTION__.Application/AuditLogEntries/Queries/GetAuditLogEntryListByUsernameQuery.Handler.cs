using MediatR;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.AuditLogEntries.Queries;

public sealed class GetAuditLogEntryListByUsernameQueryHandler(IAuditLogEntryRepository auditLogEntryRepository) : IRequestHandler<GetAuditLogEntryListByUsernameQuery, Result<GetAuditLogEntryListByUsernameQueryResponse>>
{
    private readonly IAuditLogEntryRepository _auditLogEntryRepository = auditLogEntryRepository;

    public async Task<Result<GetAuditLogEntryListByUsernameQueryResponse>> Handle(GetAuditLogEntryListByUsernameQuery request, CancellationToken cancellationToken)
    {
        var auditLogEntries = await _auditLogEntryRepository.GetByUsernameAsync(request.Username, cancellationToken);

        var response = new GetAuditLogEntryListByUsernameQueryResponse
        {
            AuditLogEntries = Mappings.AuditLogEntries.Convert(auditLogEntries)
        };

        return response;
    }
}
