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
public class UpdateUser(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPut("{id}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Update User",
        Description = "Update User",
        OperationId = "User.Update",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<int>> HandleAsync([FromRoute] int id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var command = UpdateUserCommand.Create(id, request.DisplayName, request.EmailAddress, request.Roles);

        var result = await CommandAsync(command, cancellationToken);
        return OkResult(result);
    }
}
