using MediatR;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.SharedKernel;

public class DomainEventDispatcher(IMediator mediator) : IDomainEventDispatcher
{
    public async Task DispatchAndClearEvents(IEnumerable<IDomainEvents> entitiesWithEvents)
    {
        foreach (var entity in entitiesWithEvents)
        {
            var events = entity.DomainEvents.ToArray();
            entity.ClearDomainEvents();
            foreach (var domainEvent in events)
            {
                await mediator.Publish(domainEvent).ConfigureAwait(true);
            }
        }
    }

    public async Task SendEvents<T>(T entity) where T : IDomainEvents
    {
        if (entity is IDomainEvents entityWithEvents)
            await this.DispatchAndClearEvents([entityWithEvents]);
    }

    public async Task SendEvents<T>(List<T> entities) where T : IDomainEvents
    {
        var entitiesWithEvents = new List<IDomainEvents>();

        entities.ForEach(entity =>
        {
            if(entity is IDomainEvents entityWithEvents)
                entitiesWithEvents.Add(entityWithEvents);
        });

        await this.DispatchAndClearEvents(entitiesWithEvents);
    }
}