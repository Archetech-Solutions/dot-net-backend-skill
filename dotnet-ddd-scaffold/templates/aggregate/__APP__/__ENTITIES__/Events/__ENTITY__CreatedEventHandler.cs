using MediatR;
using Microsoft.Extensions.Logging;
using __CORE__.__ENTITY__Aggregate.Events;

namespace __APP__.__ENTITIES__.Events;

public sealed class __ENTITY__CreatedEventHandler(ILogger<__ENTITY__CreatedEventHandler> logger) : INotificationHandler<__ENTITY__CreatedEvent>
{
    private readonly ILogger<__ENTITY__CreatedEventHandler> _logger = logger;

    public Task Handle(__ENTITY__CreatedEvent notification, CancellationToken cancellationToken)
    {
        // Structured logging: named placeholders, never string interpolation.
        _logger.LogInformation("__ENTITY__ created. GuidId: {GuidId} - Name: {Name}", notification.GuidId, notification.Name);
        return Task.CompletedTask;
    }
}
