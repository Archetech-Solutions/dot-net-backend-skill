using Ardalis.GuardClauses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Endpoints.Services.Controllers;

[ApiController]
public abstract class EndpointBase : ControllerBase
{
    protected ActionResult Problem(List<Error> errors)
    {
        HttpContext.Items["errors"] = errors;

        var firstError = errors[0];

        var statusCode = firstError.Type switch
        {
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(statusCode: statusCode, title: firstError.Description);
    }

    private readonly IMediator _mediator;

    protected EndpointBase(IMediator mediator) => _mediator = Guard.Against.Null(mediator);

    protected async Task<TResult> QueryAsync<TResult>(IRequest<TResult> query, CancellationToken cancellationToken = default)
    {
        return await _mediator.Send(query, cancellationToken);
    }

    protected async Task<TResult> CommandAsync<TResult>(IRequest<TResult> command, CancellationToken cancellationToken = default)
    {
        return await _mediator.Send(command, cancellationToken);
    }

    protected ActionResult OkResult<TResult>(Result<TResult> result)
    {
        return result.Match(obj => new OkObjectResult(obj),
            Problem
        );
    }
}
