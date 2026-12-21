using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Core.UserAggregate.Services;

public static class Validation
{
    public static Result<Success> CheckNewUserForEmailUniqueness(string newEmailAddress, List<User> possibleDuplicates)
    {
        if (possibleDuplicates.Any())
        {
            return possibleDuplicates.First().IsActive ? Errors.Users.DuplicateUserEmailAddress(newEmailAddress) :
                                             Errors.Users.DuplicateUserEmailAddressInActive(newEmailAddress);

        }

        return Result.Success;
    }
    public static Result<Success> CheckExistingUserForEmailUniqueness(User existingUser, string newEmailAddress, List<User> possibleDuplicates)
    {
        if (possibleDuplicates.Any(x => x.Id != existingUser.Id))
        {
            return possibleDuplicates.First().IsActive ? Errors.Users.DuplicateUserEmailAddress(newEmailAddress) :
                                             Errors.Users.DuplicateUserEmailAddressInActive(newEmailAddress);

        }

        return Result.Success;
    }

    public static Result<Success> CheckNewUserForExternalIdUniqueness(string newExternalId, List<User> possibleDuplicates)
    {
        if (possibleDuplicates.Any())
        {
            return possibleDuplicates.First().IsActive ? Errors.Users.DuplicateUserExternalId(newExternalId) :
                                             Errors.Users.DuplicateUserExternalIdInActive(newExternalId);

        }

        return Result.Success;
    }
    public static Result<Success> CheckExistingUserForExternalIdUniqueness(User existingUser, string newExternalId, List<User> possibleDuplicates)
    {
        if (possibleDuplicates.Any(x => x.Id != existingUser.Id))
        {
            return possibleDuplicates.First().IsActive ? Errors.Users.DuplicateUserExternalId(newExternalId) :
                                             Errors.Users.DuplicateUserExternalIdInActive(newExternalId);

        }

        return Result.Success;
    }
}
