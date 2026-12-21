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
public class GetAuditLogEntryListByUsername(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("username/{username}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by username",
        Description = "Get Audit Trail Log Entries by username",
        OperationId = "AuditLogEntry.List",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByUsernameQueryResponse>> HandleAsync(string username, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByUsernameQuery.Create(username);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
