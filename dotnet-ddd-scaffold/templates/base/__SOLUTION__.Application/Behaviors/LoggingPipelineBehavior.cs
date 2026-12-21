using MediatR;
using Microsoft.Extensions.Logging;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Behaviors;

public sealed class LoggingPipelineBehavior<TRequest, TResponse>(ILogger<LoggingPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResult
{
    private readonly ILogger<LoggingPipelineBehavior<TRequest, TResponse>> _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Starting request {@RequestName} {@DateTimeUtc}",
            typeof(TRequest).Name,
            DateTime.UtcNow);

        var nextResult = await next();

        if (nextResult.IsError)
        {
            _logger.LogError("Request failed {@RequestName} {@Error} {@DateTimeUtc}",
                typeof(TRequest).Name,
                nextResult.FirstError,
                DateTime.UtcNow);
        }
        else
        {
            _logger.LogDebug("Completed request {@RequestName} {@DateTimeUtc}",
                typeof(TRequest).Name,
                DateTime.UtcNow);
        }

        return nextResult;
    }
}
