using Microsoft.AspNetCore.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Endpoints.Services.Controllers;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Endpoints.Services.__X__.Authentications;
using Swashbuckle.AspNetCore.Annotations;
using __SOLUTION__.Application.__X__.AuditLogEntries.Queries;

namespace __SOLUTION__.Endpoints.Services.__X__.Controllers.AuditLogEntries;

[Authorize]
[Route(__XID__Routes.AuditLogEntries)]
public class GetAuditLogEntryById(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("{id}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entry by Id",
        Description = "Get Audit Trail Log Entry by Id",
        OperationId = "AuditLogEntry.GetById",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryByIdQueryResponse>> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryByIdQuery.Create(id);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
