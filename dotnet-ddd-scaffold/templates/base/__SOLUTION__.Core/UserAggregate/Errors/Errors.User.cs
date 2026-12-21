using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Core;


public static partial class Errors
{
    public static class Users
    {
        public static Error InvalidEmailAddress => Error.Validation("User.InvalidEmailAddress", "Invalid Email Address");
        public static Error InvalidRoleValue(string roleValue) => Error.Validation("User.InvalidRoleValue", $"'{roleValue}' is not a valid role");
        public static Error UserDoesNotExist => Error.NotFound("User.DoesNotExist", "User does not exist in Azure AD");

        public static Error DuplicateUserEmailAddressInActive(string emailAddress) => Error.Conflict(code: "User.DuplicateEmailAddressInActive", description: $"Email address '{emailAddress}' will cause duplicate. An existing inactive user with this email address already exists.");
        public static Error DuplicateUserEmailAddress(string emailAddress) => Error.Conflict(code: "User.DuplicateEmailAddress", description: $"Email address '{emailAddress}' will cause duplicate.");

        public static Error DuplicateUserExternalIdInActive(string externalId) => Error.Conflict(code: "User.DuplicateExternalIdInActive", description: $"External Id '{externalId}' will cause duplicate. An existing inactive user with this External Id already exists.");
        public static Error DuplicateUserExternalId(string externalId) => Error.Conflict(code: "User.DuplicateExternalId", description: $"External Id '{externalId}' will cause duplicate.");

    }
}
