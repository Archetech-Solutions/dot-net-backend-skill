#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

using Ardalis.GuardClauses;
using __SOLUTION__.SharedKernel;
using __SOLUTION__.SharedKernel.Extensions;

namespace __SOLUTION__.Core.UserAggregate;

public class Role : EntityBase<long>
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string Value { get; private set; }
    protected Role() { }

    public Role(long id, string name, string description, string value) : this()
    {
        Guard.Against.NullOrEmpty(name);
        Guard.Against.NullOrEmpty(description);
        Guard.Against.NullOrEmpty(value);

        Id = id;
        Name = name;
        Description = description;
        Value = value;
    }

    public static List<Role> AllRoles { get; set; } = new()
    {
        Administrator,
        Developer,
        ApiClient,

    };

    //Roles
    #region Roles

    public static Role Administrator => new(1, "System Administrator", "System Administrator",
        RoleValue.Administrator.GetDescription());

    public static Role Developer => new(2, "System Developer", "System Developer",
        RoleValue.Developer.GetDescription());
    public static Role ApiClient => new(3, "API Client", "API Client",
        RoleValue.ApiClient.GetDescription());

    #endregion
}
