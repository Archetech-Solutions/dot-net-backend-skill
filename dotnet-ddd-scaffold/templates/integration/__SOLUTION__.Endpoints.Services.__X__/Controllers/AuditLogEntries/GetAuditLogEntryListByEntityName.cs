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
public class GetAuditLogEntryListByEntityName(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("entity-name/{entityName}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator)]
    [SwaggerOperation(
        Summary = "Get Audit Trail Log Entries by Entity Name",
        Description = "Get Audit Trail Log Entries by Entity Name",
        OperationId = "AuditLogEntry.ListByEntityName",
        Tags = ["AuditLogEntries"])
    ]
    public async Task<ActionResult<GetAuditLogEntryListByEntityNameQueryResponse>> HandleAsync(string entityName, CancellationToken cancellationToken)
    {
        var query = GetAuditLogEntryListByEntityNameQuery.Create(entityName);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
