using __SOLUTION__.SharedKernel.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace __SOLUTION__.SharedKernel;

public class IdentityUserEntityBase : IdentityUser, IDomainEvents, IAuditableEntity, IEquatable<IdentityUserEntityBase>
{

    private readonly List<DomainEventBase> _domainEvents = new();

    [NotMapped]
    public IReadOnlyList<DomainEventBase> DomainEvents => _domainEvents.AsReadOnly();


    protected void RegisterDomainEvent(DomainEventBase domainEvent) => _domainEvents.Add(domainEvent);

    protected void RegisterOrReplaceDomainEvent(DomainEventBase domainEvent)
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
        if (obj is not IdentityUserEntityBase other)
            return false;

        return Equals(other);
    }

    public virtual bool Equals(IdentityUserEntityBase? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetRealType() != other.GetRealType())
            return false;

        if (Id.GetType() == typeof(Guid) &&
            (Guid.Parse($"{Id}") == Guid.Empty || Guid.Parse($"{other.Id}") == Guid.Empty))
        {
            return false;
        }

        return Id?.ToString() == other.Id?.ToString();
    }

    public static bool operator ==(IdentityUserEntityBase? a, IdentityUserEntityBase? b)
    {
        if (a is null && b is null)
            return true;

        if (a is null || b is null)
            return false;

        return a.Equals(b);
    }

    public static bool operator !=(IdentityUserEntityBase? a, IdentityUserEntityBase? b)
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