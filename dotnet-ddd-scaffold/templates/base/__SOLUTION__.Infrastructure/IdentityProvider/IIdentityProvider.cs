using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Infrastructure.IdentityProvider;

public interface IIdentityProvider
{
    //Roles
    public Result<List<Role>> GetRoles();

    //User Profile
    public Task<Result<IdentityProviderUser>> GetUserByEmailAddressAsync(string emailAddress);
    public Task<Result<List<IdentityProviderUser>>> GetAllUsersAsync();

    // User Add & Remove
    public Task<Result<Success>> RemoveUserAsync(string emailAddress);

    // Save User
    public Task<Result<Success>> SaveUserAsync(string identityProviderUserId, string emailAddress, List<Role> roles);
}
