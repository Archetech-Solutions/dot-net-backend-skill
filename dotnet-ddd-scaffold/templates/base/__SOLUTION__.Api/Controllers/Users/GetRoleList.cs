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
public class GetRoleList : EndpointBase
{
    public GetRoleList(IMediator mediator) : base(mediator) { }

    [HttpGet("roles")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Get all Roles",
        Description = "Get all Roles, including internal and external",
        OperationId = "User.RoleList",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<GetRoleListQueryResponse>> HandleAsync()
    {
        var query = GetRoleListQuery.Create();

        var queryResult = await QueryAsync(query);
        return OkResult(queryResult);
    }
}
