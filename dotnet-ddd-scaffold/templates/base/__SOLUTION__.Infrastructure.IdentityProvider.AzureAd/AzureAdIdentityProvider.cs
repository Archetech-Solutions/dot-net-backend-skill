using Ardalis.GuardClauses;
using __SOLUTION__.Core;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.ValueObjects;
using __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;
using __SOLUTION__.Infrastructure.IdentityProvider;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd;

public class AzureAdIdentityProvider : IIdentityProvider
{
    private readonly GraphApiHelper GraphApiHelper;

    public AzureAdIdentityProvider(AzureAdIdentityProviderSettings settings)
    {
        GraphApiHelper = new GraphApiHelper(settings);
    }

    internal async Task<Result<string>> AddUserAsync(string emailAddress, List<string> roles)
    {
        Guard.Against.NullOrEmpty(roles);

        var appRoles = GraphApiHelper.AppRoles;

        if (roles.Any(x => !appRoles.Any(y => y.Value == x)))
            throw new ArgumentException("Invalid role", nameof(roles));

        var user = await GraphApiHelper.GetUserAsync(emailAddress);

        if (user == null)
            return Errors.Users.UserDoesNotExist;

        Guard.Against.NullOrEmpty(user.Mail);
        Guard.Against.NullOrEmpty(user.Id);

        var existingUserRoles = await GraphApiHelper.GetAppRolesForUserAsync(emailAddress);

        foreach (var role in roles)
        {
            if (!existingUserRoles.Any(x => x.Value == role))
                await GraphApiHelper.AddRoleForUserAsync(user.Id, role);
        }

        return user.Id;
    }

    internal async Task<Result<Success>> AddUserToRole(string emailAddress, string role)
    {
        Guard.Against.NullOrEmpty(role);

        var appRoles = GraphApiHelper.AppRoles;

        if (!appRoles.Any(y => y.Value == role))
            throw new ArgumentException("Invalid role", nameof(role));

        var user = await GraphApiHelper.GetUserAsync(emailAddress);

        if (user == null)
            return Errors.Users.UserDoesNotExist;

        Guard.Against.NullOrEmpty(user.Mail);
        Guard.Against.NullOrEmpty(user.Id);

        var existingUserRoles = await GraphApiHelper.GetAppRolesForUserAsync(emailAddress);

        if (!existingUserRoles.Any(x => x.Value == role))
            await GraphApiHelper.AddRoleForUserAsync(user.Id, role);

        return Result.Success;
    }

    public async Task<Result<IdentityProviderUser>> GetUserByEmailAddressAsync(string emailAddress)
    {
        var user = await GraphApiHelper.GetUserAsync(emailAddress);

        if (user == null)
            return Errors.Users.UserDoesNotExist;

        Guard.Against.NullOrEmpty(user.Mail);
        Guard.Against.NullOrEmpty(user.Id);

        var userRoles = await GraphApiHelper.GetAppRolesForUserAsync(user.Mail);

        var roles = GetUserRoles(userRoles);
        return new IdentityProviderUser(user.Id, user.DisplayName ?? user.Mail, EmailAddress.Create(user.Mail).Value, roles);
    }

    public async Task<Result<List<IdentityProviderUser>>> GetAllUsersAsync()
    {
        var result = new List<IdentityProviderUser>();

        var roles = GraphApiHelper.GetApplicationRoles();
        var roleAssignments = await GraphApiHelper.GetAppRoleAssignmentsForAllUsersAsync();

        List<string> userIds = roleAssignments.Select(x => x.PrincipalId?.ToString() ?? string.Empty).Distinct().ToList();
        var users = await GraphApiHelper.GetListOfUsersAsync(userIds);

        users.ForEach(user =>
        {
            Guard.Against.NullOrEmpty(user.Mail);
            Guard.Against.NullOrEmpty(user.Id);

            var userRoles = GetUserRoles(roleAssignments.Where(x => x.PrincipalId.ToString() == user.Id).ToList(), roles);

            if (userRoles.Count > 0) //Skip users not assigned to any role
            {
                var newUser = new IdentityProviderUser(user.Id, user.DisplayName ?? user.Mail, EmailAddress.Create(user.Mail).Value, userRoles);
                result.Add(newUser);
            }
        });

        return result;
    }

    public async Task<Result<Success>> RemoveUserAsync(string emailAddress)
    {
        var user = await GraphApiHelper.GetUserAsync(emailAddress);

        if (user == null)
            return Errors.Users.UserDoesNotExist;

        Guard.Against.NullOrEmpty(user.Mail);
        Guard.Against.NullOrEmpty(user.Id);

        var existingUserRoleAssignments = await GraphApiHelper.GetAppRoleAssignmentsForUserAsync(user.Id);

        foreach (var roleAssignmentId in existingUserRoleAssignments.Select(x => x.Id))
        {
            if (roleAssignmentId != null)
                await GraphApiHelper.RemoveRoleForUserAsync(roleAssignmentId);
        }

        return Result.Success;
    }
    internal async Task<Result<Success>> RemoveUserFromRoleAsync(string emailAddress, string role)
    {
        Guard.Against.NullOrEmpty(role);

        var appRoles = GraphApiHelper.AppRoles;
        var appRole = appRoles.Find(y => y.Value == role);

        if (appRole == null)
            throw new ArgumentException("Invalid role", nameof(role));

        var user = await GraphApiHelper.GetUserAsync(emailAddress);

        if (user == null)
            return Errors.Users.UserDoesNotExist;

        Guard.Against.NullOrEmpty(user.Mail);
        Guard.Against.NullOrEmpty(user.Id);

        var existingUserRoleAssignments = await GraphApiHelper.GetAppRoleAssignmentsForUserAsync(user.Id);

        var roleAssignment = existingUserRoleAssignments.Find(x => x.AppRoleId == appRole.Id);

        if (roleAssignment?.Id != null)
            await GraphApiHelper.RemoveRoleForUserAsync(roleAssignment.Id);

        return Result.Success;
    }
    private static List<Role> GetUserRoles(List<Microsoft.Graph.Models.AppRole> userRoles)
    {
        List<Role> roles = new();

        userRoles?.ForEach(role =>
        {
            Guard.Against.Null(role.Id);
            Guard.Against.Null(role.Value);

            var appRole = Role.AllRoles.First(x => x.Value == role.Value);

            roles.Add(appRole);
        });

        return roles;
    }

    private static List<Role> GetUserRoles(List<Microsoft.Graph.Models.AppRoleAssignment> userRoleAssignments,
                                    List<Microsoft.Graph.Models.AppRole> appRoles)
    {
        List<Role> roles = new();

        userRoleAssignments.ForEach(roleAssignment =>
        {
            Guard.Against.Null(roleAssignment.AppRoleId);
            var role = appRoles.Find(x => x.Id == roleAssignment.AppRoleId);

            if (role != null)
            {
                Guard.Against.Null(role.Id);
                Guard.Against.Null(role.Value);

                var appRole = Role.AllRoles.First(x => x.Value == role.Value);
                roles.Add(appRole);
            }
        });

        return roles;
    }

    public Result<List<Role>> GetRoles()
    {
        var appRoles = GraphApiHelper.AppRoles;
        var roles = new List<Role>();
        roles.AddRange(appRoles.Select(role =>
        {
            Guard.Against.Null(role.Id);
            Guard.Against.Null(role.Value);

            var appRole = Role.AllRoles.First(x => x.Value == role.Value);

            return appRole;
        }));

        return roles;
    }

    public async Task<Result<Success>> SaveUserAsync(string identityProviderUserId, string emailAddress, List<Role> roles)
    {
        Guard.Against.NullOrEmpty(identityProviderUserId);

        var userRoleAssignments = await GraphApiHelper.GetAppRoleAssignmentsForUserAsync(identityProviderUserId);
        var appRoles = GraphApiHelper.AppRoles;
        var userRoleAssignmentValues = appRoles.Where(x => userRoleAssignments.Any(y => y.AppRoleId == x.Id)).ToList();

        var rolesToAdd = roles.Where(x =>
        {
            return !userRoleAssignmentValues.Any(y => y.Value?.ToString() == x.Value);
        }).ToList();

        var rolesToRemove = userRoleAssignmentValues.Where(x => !roles.Any(y => y.Value == x.Value)).ToList();

        foreach (var role in rolesToAdd)
        {
            await GraphApiHelper.AddRoleForUserAsync(identityProviderUserId, role.Value);
        }

        foreach (var roleAssignmentId in rolesToRemove.Select(x => x.Id))
        {
            var id = roleAssignmentId.ToString();
            Guard.Against.NullOrEmpty(id);
            var assignmentId = userRoleAssignments.First(x => x.AppRoleId.ToString() == id).Id;
            Guard.Against.NullOrEmpty(assignmentId);
            await GraphApiHelper.RemoveRoleForUserAsync(assignmentId);
        }

        return Result.Success;
    }
}
