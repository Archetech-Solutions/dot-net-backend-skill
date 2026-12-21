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
public class GetUserByEmail(IMediator mediator) : EndpointBase(mediator)
{
    [HttpGet("email/{emailAddress}")]
    [AuthorizeRoles(RoleValue.Developer, RoleValue.Administrator, RoleValue.ApiClient)]
    [SwaggerOperation(
        Summary = "Get User by email address",
        Description = "Get User by email address Includes linked Roles",
        OperationId = "User.GetByEmail",
        Tags = ["Users"])
    ]
    public async Task<ActionResult<GetUserByEmailQueryResponse>> HandleAsync(string emailAddress, CancellationToken cancellationToken)
    {
        var query = GetUserByEmailQuery.Create(emailAddress);

        var queryResult = await QueryAsync(query, cancellationToken);
        return OkResult(queryResult);
    }
}
