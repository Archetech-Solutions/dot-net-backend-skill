using __SOLUTION__.SharedKernel.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace __SOLUTION__.SharedKernel;

public class EntityDomainBase : IDomainEvents
{
    [NotMapped]
    public IReadOnlyList<DomainEventBase> DomainEvents => _domainEvents.AsReadOnly();

    private readonly List<DomainEventBase> _domainEvents = [];

    public void RegisterDomainEvent(DomainEventBase domainEvent) => _domainEvents.Add(domainEvent);

    public void RegisterOrReplaceDomainEvent(DomainEventBase domainEvent)
    {
        _domainEvents.RemoveAll(x => x.GetType() == domainEvent.GetType());
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}