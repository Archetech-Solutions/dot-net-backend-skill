#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

using __CORE__.__ENTITY__Aggregate.Events;
using __SOLUTION__.SharedKernel;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __CORE__.__ENTITY__Aggregate;

public class __ENTITY__ : EntityBase<long>, IAggregateRoot
{
    public Guid GuidId { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    // Required by EF Core
    protected __ENTITY__() { }

    public static Result<__ENTITY__> Create(string name)
    {
        var new__ENTITY__ = new __ENTITY__
        {
            GuidId = Guid.NewGuid(),
            Name = name,
            IsActive = true
        };

        new__ENTITY__.RegisterOrReplaceDomainEvent(new __ENTITY__CreatedEvent(new__ENTITY__.GuidId, name));

        return new__ENTITY__;
    }

    public Result<Success> Update(string name)
    {
        Name = name;
        return Result.Success;
    }

    public void Reactivate()
    {
        IsActive = true;
    }

    public void MakeObsolete()
    {
        IsActive = false;
    }
}
