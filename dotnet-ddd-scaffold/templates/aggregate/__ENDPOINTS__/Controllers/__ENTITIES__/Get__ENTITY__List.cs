using MediatR;
using Microsoft.AspNetCore.Mvc;
using __APP__.__ENTITIES__.Queries;
using __ENDPOINTBASE_NS__;
using __ENDPOINTS__.Authentications;
using __SOLUTION__.Core.UserAggregate;
using Swashbuckle.AspNetCore.Annotations;

namespace __ENDPOINTS__.Controllers.__ENTITIES__;

[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer)]
[Route(__ROUTES__.__ENTITIES__)]
public class Get__ENTITY__List(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet()]
    [SwaggerOperation(
        Summary = "Get __ENTITIES__",
        Description = "Get __ENTITIES__",
        OperationId = "__ENTITY__.List",
        Tags = ["__ENTITIES__"])
    ]
    public async Task<ActionResult<Get__ENTITY__ListQueryResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var query = Get__ENTITY__ListQuery.Create();
        var queryResult = await QueryAsync(query, cancellationToken).ConfigureAwait(true);
        return OkResult(queryResult);
    }
}
