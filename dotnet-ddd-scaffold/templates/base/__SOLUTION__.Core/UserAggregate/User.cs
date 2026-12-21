#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

using __SOLUTION__.Core.UserAggregate.Events;
using __SOLUTION__.Core.UserAggregate.ValueObjects;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.SharedKernel;
using __SOLUTION__.Utilities.Result;
using Ardalis.GuardClauses;

namespace __SOLUTION__.Core.UserAggregate;

public class User : EntityBase<long>, IAggregateRoot
{
    public string DisplayName { get; private set; }
    public EmailAddress EmailAddress { get; private set; }
    public string ExternalId { get; private set; }

    private readonly List<UserRole> userRoles = new List<UserRole>();
    public virtual IReadOnlyCollection<UserRole> UserRoles => userRoles.AsReadOnly();

    public bool IsActive { get; private set; }

    protected User() { }

    public static Result<User> Create(string displayName, EmailAddress emailAddress, List<Role> roles, string externalId, bool isActive = true)
    {

        var user = new User()
        {
            DisplayName = displayName,
            EmailAddress = emailAddress,
            IsActive = isActive,
            ExternalId = externalId
        };

        roles.ForEach(role => user.userRoles.Add(new UserRole(user, role)));
        user.RegisterOrReplaceDomainEvent(new UserRolesUpdatedEvent(user.ExternalId, user.EmailAddress, user.UserRoles.Select(x => x.Role).ToList()));

        return user;
    }

    public Result<Success> AddRole(Role role)
    {
        Guard.Against.Null(role);


        if (userRoles.All(x => x.Role != role))
            userRoles.Add(new UserRole(this, role));

        RegisterOrReplaceDomainEvent(new UserRolesUpdatedEvent(ExternalId, EmailAddress, UserRoles.Select(x => x.Role).ToList()));

        return Result.Success;
    }

    public void RemoveRole(Role role)
    {
        Guard.Against.Null(role);

        var existingUserRole = userRoles.Find(x => x.Role == role);
        if (existingUserRole != null)
        {
            RegisterOrReplaceDomainEvent(new UserRolesUpdatedEvent(ExternalId, EmailAddress, UserRoles.Select(x => x.Role).ToList()));
            userRoles.Remove(existingUserRole);
        }
    }

    public Result<Success> UpdateBasicInfo(string displayName, string emailAddress)
    {
        DisplayName = displayName;
        var emailAddressResult = EmailAddress.Create(emailAddress);
        if (emailAddressResult.IsError)
            return emailAddressResult.Errors;

        EmailAddress = emailAddressResult.Value;

        userRoles.Clear();

        return Result.Success;
    }

    public Result<Success> UpdateRoles(List<Role> roles)
    {
        userRoles.RemoveAll(original => !roles.Any(x => x.Id == original.RoleId));

        var newRoles = roles.Where(newRole => !userRoles.Any(original => original.RoleId == newRole.Id)).ToList();
        userRoles.AddRange(newRoles.Select(role => new UserRole(this, role)).ToList());

        RegisterOrReplaceDomainEvent(new UserRolesUpdatedEvent(ExternalId, EmailAddress, UserRoles.Select(x => x.Role).ToList()));
        return Result.Success;
    }

    public void DeactivateUser()
    {
        IsActive = false;
        //Remove all user roles - AD must be updated and roles removed there, else user can still get a token with roles
        UpdateRoles(new List<Role>());
    }
    public void ReactivateUser()
    {
        IsActive = true;
    }
}
