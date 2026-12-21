namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAndClearEvents(IEnumerable<IDomainEvents> entitiesWithEvents);
    Task SendEvents<T>(T entity) where T : IDomainEvents;
    Task SendEvents<T>(List<T> entities) where T : IDomainEvents;
}
