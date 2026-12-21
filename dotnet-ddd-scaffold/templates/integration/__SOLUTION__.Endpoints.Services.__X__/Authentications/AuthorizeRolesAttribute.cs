using Microsoft.AspNetCore.Authorization;
using __SOLUTION__.SharedKernel.Extensions;
using __SOLUTION__.Core.UserAggregate;

namespace __SOLUTION__.Endpoints.Services.__X__.Authentications;

public class AuthorizeRolesAttribute : AuthorizeAttribute
{
    public AuthorizeRolesAttribute(params RoleValue[] authorizedRoles)
    {
        if (authorizedRoles == null || authorizedRoles.Length == 0)
        {
            throw new ArgumentException("At least one role must be specified", nameof(authorizedRoles));
        }

        // Get the exact role names from Azure AD that match your enum values
        // Make sure the descriptions EXACTLY match what's in the token
        var roleNames = new List<string>();

        foreach (var role in authorizedRoles)
        {
            // Get the description (which should be the role name in Azure AD)
            string roleName = role.GetDescription();

            // Add to the list if not empty
            if (!string.IsNullOrEmpty(roleName))
            {
                roleNames.Add(roleName);
            }
        }

        // Check if we have any valid roles
        if (roleNames.Count == 0)
        {
            throw new ArgumentException("No valid role names were found from the provided roles", nameof(authorizedRoles));
        }

        // Join the valid role names with commas
        Roles = string.Join(",", roleNames);
    }
}
