using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Application.__X__.AuditLogEntries.Queries;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Endpoints.Services.Controllers;
using __SOLUTION__.Endpoints.Services.__X__.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Endpoints.Services.__X__.Controllers.AuditLogEntries;

[Authorize]
[Route(__XID__Routes.AuditLogEntries)]
public class GetAuditLogEntryListByCorrelationId(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("correlation-id/{correlationId}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by Correlation Id",
        Description = "Get Audit Trail Log Entries by Correlation Id",
        OperationId = "AuditLogEntry.ListByCorrelationId",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByCorrelationIdQueryResponse>> HandleAsync(string correlationId, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByCorrelationIdQuery.Create(correlationId);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
