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
public class Get__ENTITY__ById(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get __ENTITY__ by Id",
        Description = "Get __ENTITY__ by Id",
        OperationId = "__ENTITY__.GetById",
        Tags = ["__ENTITIES__"])
    ]
    public async Task<ActionResult<Get__ENTITY__ByIdQueryResponse>> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var query = Get__ENTITY__ByIdQuery.Create(id);
        var queryResult = await QueryAsync(query, cancellationToken).ConfigureAwait(true);
        return OkResult(queryResult);
    }
}
