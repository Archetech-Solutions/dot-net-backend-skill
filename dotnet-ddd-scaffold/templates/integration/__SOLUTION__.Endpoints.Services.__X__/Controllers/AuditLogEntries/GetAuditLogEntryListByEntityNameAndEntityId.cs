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
public class GetAuditLogEntryListByEntityNameAndEntityId(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("entity-name/{entityName}/entity-id/{entityId}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by Entity Name And Entity Id",
        Description = "Get Audit Trail Log Entries by Entity Name And Entity Id",
        OperationId = "AuditLogEntry.ListByEntityNameAndEntityId",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByEntityNameAndEntityIdQueryResponse>> HandleAsync(string entityName, string entityId, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByEntityNameAndEntityIdQuery.Create(entityName, entityId);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
