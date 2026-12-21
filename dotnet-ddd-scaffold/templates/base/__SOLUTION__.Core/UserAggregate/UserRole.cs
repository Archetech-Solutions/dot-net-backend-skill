#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

using Ardalis.GuardClauses;
using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Core.UserAggregate;

public class UserRole : EntityBase<long>
{
    public long UserId { get; }
    public virtual User User { get; }
    public long RoleId { get; }
    public virtual Role Role { get; }

    public UserRole() { }

    public UserRole(User user, Role role)
    {
        Guard.Against.Null(user);
        Guard.Against.Null(role);
        Guard.Against.Null(user.Id);

        User = user;
        Role = role;

        UserId = user.Id;
        RoleId = role.Id;
    }
}
