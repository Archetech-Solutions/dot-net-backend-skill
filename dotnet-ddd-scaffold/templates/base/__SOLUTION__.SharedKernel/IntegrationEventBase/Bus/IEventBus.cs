using __SOLUTION__.SharedKernel.IntegrationEventBase.Commands;
using __SOLUTION__.SharedKernel.IntegrationEventBase.Events;

namespace __SOLUTION__.SharedKernel.IntegrationEventBase.Bus;

public interface IEventBus
{
    Task SendCommand<T>(T command) where T : Command;

    void Publish<T>(T @event) where T : Event;

    void Subscribe<T, TH>()
        where T : Event
        where TH : IEventHandler<T>;
}