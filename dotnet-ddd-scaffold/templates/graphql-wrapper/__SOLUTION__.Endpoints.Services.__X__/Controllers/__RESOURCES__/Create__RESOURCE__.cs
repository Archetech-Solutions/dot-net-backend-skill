using MediatR;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.__X__.__RESOURCE__.Commands;
using __SOLUTION__.Endpoints.Services.Controllers;
using __SOLUTION__.Endpoints.Services.__X__.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Endpoints.Services.__X__.Controllers.__RESOURCES__;

[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer, RoleValue.ApiClient)]
[Route(__XID__Routes.__RESOURCES__)]
public class Create__RESOURCE__(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPost()]
    [SwaggerOperation(
        Summary = "Create __RESOURCE__",
        Description = "Create __RESOURCE__ through the GraphQL API",
        OperationId = "__RESOURCE__.Create",
        Tags = ["__RESOURCES__"])
    ]
    public async Task<ActionResult<long>> HandleAsync([FromBody] Add__RESOURCE__Command request, CancellationToken cancellationToken)
    {
        var result = await CommandAsync(request, cancellationToken).ConfigureAwait(true);
        return OkResult(result);
    }
}
