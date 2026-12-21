using MediatR;
using Microsoft.AspNetCore.Mvc;
using __CORE__.__ENTITY__Aggregate.Commands;
using __ENDPOINTBASE_NS__;
using __ENDPOINTS__.Authentications;
using __SOLUTION__.Core.UserAggregate;
using Swashbuckle.AspNetCore.Annotations;

namespace __ENDPOINTS__.Controllers.__ENTITIES__;

[AuthorizeRoles(RoleValue.Administrator, RoleValue.Developer)]
[Route(__ROUTES__.__ENTITIES__)]
public class Make__ENTITY__Obsolete(IMediator mediator) : EndpointBase(mediator)
{
    [HttpPut("{id}/make-obsolete")]
    [SwaggerOperation(
        Summary = "Mark __ENTITY__ as obsolete",
        Description = "Mark __ENTITY__ as obsolete",
        OperationId = "__ENTITY__.MarkObsolete",
        Tags = ["__ENTITIES__"])
    ]
    public async Task<ActionResult<long>> HandleAsync(long id, CancellationToken cancellationToken)
    {
        var command = Make__ENTITY__ObsoleteCommand.Create(id);
        var result = await CommandAsync(command, cancellationToken).ConfigureAwait(true);
        return OkResult(result);
    }
}
