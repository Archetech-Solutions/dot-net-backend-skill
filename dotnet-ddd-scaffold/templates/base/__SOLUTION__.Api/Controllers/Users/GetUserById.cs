using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Application.Users.Queries;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Api.Controllers;
using __SOLUTION__.Api.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Api.Controllers.Users;

[Authorize]
[Route(Routes.Users)]
public class GetUserById(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("{id}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Get User by Id",
        Description = "Get User by Id Includes linked Roles",
        OperationId = "User.GetById",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<GetUserByIdQueryResponse>> HandleAsync(int id, CancellationToken cancellationToken)
    {
        var query = GetUserByIdQuery.Create(id);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
