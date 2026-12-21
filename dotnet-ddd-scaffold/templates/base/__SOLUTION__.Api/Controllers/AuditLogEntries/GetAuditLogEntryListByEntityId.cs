using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Application.AuditLogEntries.Queries;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Api.Controllers;
using __SOLUTION__.Api.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Api.Controllers.AuditLogEntries;

[Authorize]
[Route(Routes.AuditLogEntries)]
public class GetAuditLogEntryListByEntityId(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("entity-id/{entityId}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by Entity Id",
        Description = "Get Audit Trail Log Entries by Entity Id",
        OperationId = "AuditLogEntry.ListByEntityId",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByEntityIdQueryResponse>> HandleAsync(string entityId, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByEntityIdQuery.Create(entityId);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
