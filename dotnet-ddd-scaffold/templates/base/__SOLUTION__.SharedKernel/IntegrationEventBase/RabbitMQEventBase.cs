using __SOLUTION__.SharedKernel.IntegrationEventBase.Bus;

namespace __SOLUTION__.SharedKernel.IntegrationEventBase;

public abstract class RabbitMQEventBase 
{
    protected readonly IEventBus _bus;
    protected RabbitMQEventBase(IEventBus bus)
    {
        _bus = bus;
    }
}