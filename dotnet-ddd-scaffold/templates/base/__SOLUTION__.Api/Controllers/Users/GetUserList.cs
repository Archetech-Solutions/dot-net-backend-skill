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
public class GetUserList(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet()]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Get Users",
        Description = "Get Users including linked Roles",
        OperationId = "User.List",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<GetUserListQueryResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var query = GetUserListQuery.Create();

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
