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
public class DeactivateUser(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPut("{id}/deactivate")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Deactivate User",
        Description = "Deactivate User",
        OperationId = "User.Deactivate",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<int>> HandleAsync([FromRoute] int id)
    {
        var command = DeactivateUserCommand.Create(id);

        var result = await CommandAsync(command);
        return OkResult(result);
    }
}
