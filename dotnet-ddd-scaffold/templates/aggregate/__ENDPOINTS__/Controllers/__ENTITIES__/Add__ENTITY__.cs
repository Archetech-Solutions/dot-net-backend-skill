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
public class Add__ENTITY__(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPost()]
    [SwaggerOperation(
        Summary = "Add __ENTITY__",
        Description = "Add __ENTITY__",
        OperationId = "__ENTITY__.Add",
        Tags = ["__ENTITIES__"])
    ]
    public async Task<ActionResult<long>> HandleAsync([FromBody] Add__ENTITY__Command request, CancellationToken cancellationToken)
    {
        var result = await CommandAsync(request, cancellationToken).ConfigureAwait(true);
        return OkResult(result);
    }
}
