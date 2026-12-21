namespace __SOLUTION__.SharedKernel.IntegrationEventBase.Bus;

public interface IEventHandler<in TEvent> : IEventHandler
{
    Task Handle(TEvent @event);
}

public interface IEventHandler
{

}