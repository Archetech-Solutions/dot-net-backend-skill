using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.IdentityProvider;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;

public class SqliteIdentityProvider : IIdentityProvider
{
    private readonly AppDbContext _dbContext;
    public SqliteIdentityProvider(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public Result<List<__SOLUTION__.Core.UserAggregate.Role>> GetRoles()
    {
        return _dbContext.Roles
                         .Select(x => new __SOLUTION__.Core.UserAggregate.Role(x.Id, x.Name, x.Description, x.Value))
                         .ToList();
    }
    public async Task<Result<IdentityProviderUser>> GetUserByEmailAddressAsync(string emailAddress)
    {
        var users = await GetAllUsersAsync();
        var user = users.Value.Find(x => x.EmailAddress == emailAddress);
        return user ?? (Result<IdentityProviderUser>)__SOLUTION__.Core.Errors.Users.UserDoesNotExist;
    }
    public async Task<Result<IdentityProviderUser>> GetUserByIdAsync(string id)
    {
        var users = await GetAllUsersAsync();
        var user = users.Value.Find(x => x.Id == id);
        return user ?? (Result<IdentityProviderUser>)__SOLUTION__.Core.Errors.Users.UserDoesNotExist;
    }
    public async Task<Result<List<IdentityProviderUser>>> GetAllUsersAsync()
    {
        var roles = GetRoles();
        var ret = new List<IdentityProviderUser>();

        await _dbContext.Users.ForEachAsync(x =>
        {
            var result = new List<__SOLUTION__.Core.UserAggregate.Role>();

            var userRoles = _dbContext.UserRoles
                                        .Where(xx => xx.UserId == x.Id)
                                        .ToList();
            userRoles.ForEach(ur =>
            {
                var role = roles.Value.First(r => r.Id == ur.RoleId);
                var userRole = new __SOLUTION__.Core.UserAggregate.Role(role.Id, role.Name, role.Description, role.Value);
                result.Add(userRole);
            });

            ret.Add(new IdentityProviderUser(x.Id.ToString(),
                                             x.Email, // Do not have a name in Sqlite DB
                                             x.Email,
                                             result));

        });

        return ret;
    }
    internal async Task<Result<string>> AddUserAsync(string id, string emailAddress, List<string> roles)
    {
        var user = _dbContext.Users.FirstOrDefault(u => u.Email == emailAddress);
        if (user == null)
        {
            user = new User { Email = emailAddress };
            _dbContext.Users.Add(user);
            user.Id = new Guid(id);
            await _dbContext.SaveChangesAsync();
        }

        foreach (var roleValue in roles)
        {
            var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Value == roleValue);
            if (role == null)
                throw new ArgumentException("Role does not exist");

            var roleAssignment = await _dbContext.UserRoles.FirstOrDefaultAsync(r => r.RoleId == role.Id && r.UserId == user.Id);
            if (roleAssignment == null)
            {
                _dbContext.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            }
        }
        await _dbContext.SaveChangesAsync();
        return user.Id.ToString();
    }
    public async Task<Result<Success>> RemoveUserAsync(string emailAddress)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == emailAddress);
        if (user == null)
        {
            return Error.Failure($"User with emailAddress {emailAddress} not found.");
        }
        var userRoles = _dbContext.UserRoles.Where(x => x.UserId == user.Id);

        _dbContext.UserRoles.RemoveRange(userRoles);
        await _dbContext.SaveChangesAsync();
        return Result.Success;
    }
    internal async Task<Result<Success>> AddUserToRole(string emailAddress, string role)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == emailAddress);
        if (user == null)
            throw new ArgumentException("User does not exist");

        var roleEntity = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Value == role);
        if (roleEntity == null)
            throw new ArgumentException("Role does not exist");

        if (!_dbContext.UserRoles.Any(x => x.UserId == user.Id && x.RoleId == roleEntity.Id))
        {
            var userRole = new UserRole { UserId = user.Id, RoleId = roleEntity.Id };
            _dbContext.UserRoles.Add(userRole);
            await _dbContext.SaveChangesAsync();
        }

        return Result.Success;
    }

    internal async Task<Result<Success>> RemoveUserFromRoleAsync(string emailAddress, string role)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == emailAddress);
        if (user == null)
        {
            return Error.Failure($"User with emailAddress {emailAddress} not found.");
        }
        var roleEntity = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Value == role);
        if (roleEntity == null)
        {
            return Error.Failure($"Role '{role}' not found.");
        }

        var roleUser = await _dbContext.UserRoles.FirstOrDefaultAsync(r => r.RoleId == roleEntity.Id && r.UserId == user.Id);
        if (roleUser == null)
            return Result.Success;

        _dbContext.UserRoles.Remove(roleUser);

        await _dbContext.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<Result<Success>> SaveUserAsync(string identityProviderUserId, string emailAddress, List<__SOLUTION__.Core.UserAggregate.Role> roles)
    {
        var existingUser = await GetUserByIdAsync(identityProviderUserId);
        if (existingUser.IsError && existingUser.FirstError == __SOLUTION__.Core.Errors.Users.UserDoesNotExist)
        {
            await AddUserAsync(identityProviderUserId, emailAddress, roles.Select(x => x.Value).ToList());
            return Result.Success;
        }

        var providerRoles = GetRoles();
        var userId = new Guid(identityProviderUserId);
        var userRoleAssignments = _dbContext.UserRoles.Where(x => x.UserId == userId).ToList();
        var userRoleAssignmentValues = providerRoles.Value.Where(x => userRoleAssignments.Any(y => y.RoleId == x.Id)).ToList();
        var rolesToAdd = roles.Where(x => !userRoleAssignmentValues.Any(y => y.Value == x.Value)).ToList();
        var rolesToRemove = userRoleAssignmentValues.Where(x => !roles.Any(y => y.Value == x.Value)).ToList();

        foreach (var role in rolesToAdd)
        {
            await AddUserToRole(emailAddress, role.Value);
        }

        foreach (var roleAssignment in rolesToRemove)
        {
            var role = providerRoles.Value.First(x => x.Value == roleAssignment.Value);
            await RemoveUserFromRoleAsync(emailAddress, role.Value);
        }

        await _dbContext.SaveChangesAsync();

        return Result.Success;
    }
}
