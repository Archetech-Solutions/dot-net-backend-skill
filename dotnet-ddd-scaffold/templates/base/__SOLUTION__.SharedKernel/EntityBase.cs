#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.SharedKernel;

public abstract class EntityBase<TId> : IDomainEvents, IAuditableEntity, IEquatable<EntityBase<TId>>
{
    [Key]
    public TId? Id { get; set; }

    private readonly List<DomainEventBase> _domainEvents = new();

    [NotMapped]
    public IReadOnlyList<DomainEventBase> DomainEvents => _domainEvents.AsReadOnly();

 
    public void RegisterDomainEvent(DomainEventBase domainEvent) => _domainEvents.Add(domainEvent);
   
    public void RegisterOrReplaceDomainEvent(DomainEventBase domainEvent)
    {
        _domainEvents.RemoveAll(x => x.GetType() == domainEvent.GetType());
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    [Required, MaxLength(450)]
    public string CreatedBy { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset CreatedOn { get; set; }

    [MaxLength(450)]
    public string? ModifiedBy { get; set; } = string.Empty;

    public DateTimeOffset? ModifiedOn { get; set; }

    

    public override bool Equals(object? obj)
    {
        if (obj is not EntityBase<TId> other)
            return false;

        return Equals(other);
    }

    public virtual bool Equals(EntityBase<TId>? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetRealType() != other.GetRealType())
            return false;

        if (typeof(TId) == typeof(int) &&
            (int.Parse($"{Id}") == 0 || int.Parse($"{other.Id}") == 0))
        {
            return false;
        }

        return Id?.ToString() == other.Id?.ToString();
    }

    public static bool operator ==(EntityBase<TId>? a, EntityBase<TId>? b)
    {
        if (a is null && b is null)
            return true;

        if (a is null || b is null)
            return false;

        return a.Equals(b);
    }

    public static bool operator !=(EntityBase<TId>? a, EntityBase<TId>? b)
    {
        return !(a == b);
    }

    public override int GetHashCode()
    {
        return (GetRealType().ToString() + Id).GetHashCode();
    }

    private Type GetRealType()
    {
        var type = GetType();

        if (type.ToString().Contains("Castle.Proxies."))
            return type.BaseType ?? type;

        return type;
    }
}