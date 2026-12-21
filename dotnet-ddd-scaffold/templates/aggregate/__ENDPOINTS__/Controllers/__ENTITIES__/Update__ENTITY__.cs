using MediatR;
using Microsoft.AspNetCore.Mvc;
using __CORE__.__ENTITY__Aggregate.Commands;
using __ENDPOINTBASE_NS__;
using __ENDPOINTS__.Authentications;
using __SOLUTION__.Core.UserAggregate;
using Swashbuckle.AspNetCore.Annotations;

namespace __ENDPOINTS__.Controllers.__ENTITIES__;

[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer)]
[Route(__ROUTES__.__ENTITIES__)]
public class Update__ENTITY__(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPut("{id}")]
    [SwaggerOperation(
        Summary = "Update __ENTITY__",
        Description = "Update __ENTITY__",
        OperationId = "__ENTITY__.Update",
        Tags = ["__ENTITIES__"])
    ]
    public async Task<ActionResult<long>> HandleAsync([FromRoute] long id, [FromBody] Update__ENTITY__Request request, CancellationToken cancellationToken)
    {
        var command = Update__ENTITY__Command.Create(id, request.Name);
        var result = await CommandAsync(command, cancellationToken).ConfigureAwait(true);
        return OkResult(result);
    }
}
