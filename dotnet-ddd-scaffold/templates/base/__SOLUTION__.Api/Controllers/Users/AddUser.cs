using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.Commands;
using __SOLUTION__.Api.Controllers;
using __SOLUTION__.Api.Authentications;
using Swashbuckle.AspNetCore.Annotations;

namespace __SOLUTION__.Api.Controllers.Users;

[Authorize]
[Route(Routes.Users)]
public class AddUser(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPost()]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Add New User",
        Description = "Add New User",
        OperationId = "User.Add",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<int>> HandleAsync([FromBody] AddUserCommand request, CancellationToken cancellationToken)
    {
        var result = await CommandAsync(request, cancellationToken);
        return OkResult(result);
    }
}
