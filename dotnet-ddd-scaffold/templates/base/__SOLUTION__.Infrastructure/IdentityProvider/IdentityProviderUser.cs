using __SOLUTION__.Core.UserAggregate;

namespace __SOLUTION__.Infrastructure.IdentityProvider;


public sealed class IdentityProviderUser
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string EmailAddress { get; private set; }
    public List<Role> Roles { get; private set; }

    public void AddRole(Role role)
    {
        if (Roles.All(x => x.Value != role.Value))
            Roles.Add(role);
    }
    public void RemoveRole(Role role)
    {
        if (Roles.Any(x => x.Value == role.Value))
            Roles.Remove(role);
    }

    public IdentityProviderUser(string id, string name, string emailAddress, List<Role> roles)
    {
        Id = id;
        Name = name;
        EmailAddress = emailAddress;
        Roles = roles;
    }
}

