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
public class GetAuditLogEntryListByActionType(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("action-type/{actionType}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by Action Type",
        Description = "Get Audit Trail Log Entries by Action Type",
        OperationId = "AuditLogEntry.ListByActionType",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByActionTypeQueryResponse>> HandleAsync(string actionType, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByActionTypeQuery.Create(actionType);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
