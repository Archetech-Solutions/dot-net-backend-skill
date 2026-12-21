using MediatR;

namespace __SOLUTION__.SharedKernel.IntegrationEventBase.Events;

public abstract class Message : IRequest<bool>
{
    public string MessageType { get; protected set; }
    public Guid AggregateId { get; protected set; }

    protected Message()
    {
        MessageType = GetType().Name;
    }
}