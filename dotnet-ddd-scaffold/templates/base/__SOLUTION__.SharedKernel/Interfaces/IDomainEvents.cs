namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IDomainEvents
{
    public IReadOnlyList<DomainEventBase> DomainEvents { get; }
    public void ClearDomainEvents();
}
