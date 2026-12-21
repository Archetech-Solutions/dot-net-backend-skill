using MediatR;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Application.__X__.__RESOURCES__.Queries;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Endpoints.Services.Controllers;
using __SOLUTION__.Endpoints.Services.__X__.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Endpoints.Services.__X__.Controllers.__RESOURCES__;

[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer, RoleValue.ApiClient)]
[Route(__XID__Routes.__RESOURCES__)]
public class Get__RESOURCE__ById(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get __RESOURCE__ by Id",
        Description = "Get __RESOURCE__ by Id from the GraphQL API",
        OperationId = "__RESOURCE__.GetById",
        Tags = ["__RESOURCES__"])
    ]
    public async Task<ActionResult<Get__RESOURCE__ByIdQueryResponse>> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var query = Get__RESOURCE__ByIdQuery.Create(id);
        var queryResult = await QueryAsync(query, cancellationToken).ConfigureAwait(true);
        return OkResult(queryResult);
    }
}
