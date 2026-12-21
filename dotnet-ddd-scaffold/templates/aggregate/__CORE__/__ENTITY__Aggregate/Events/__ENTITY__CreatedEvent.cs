using __SOLUTION__.SharedKernel;

namespace __CORE__.__ENTITY__Aggregate.Events;

// Domain events are past tense and carry primitives only; they are dispatched after SaveChanges.
public class __ENTITY__CreatedEvent(Guid guidId, string name) : DomainEventBase
{
    public Guid GuidId { get; } = guidId;
    public string Name { get; } = name;
}
