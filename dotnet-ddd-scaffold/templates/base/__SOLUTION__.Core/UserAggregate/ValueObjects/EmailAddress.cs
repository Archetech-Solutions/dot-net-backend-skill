using __SOLUTION__.SharedKernel;
using __SOLUTION__.Utilities.Result;
using System.Text.RegularExpressions;

namespace __SOLUTION__.Core.UserAggregate.ValueObjects;

public sealed class EmailAddress : ValueObject
{
    public string Value { get; }

    private EmailAddress(string emailAddress)
    {
        Value = emailAddress;
    }

    public static Result<EmailAddress> Create(string emailAddress)
    {
        if (!IsValidEmail(emailAddress))
            return Errors.Users.InvalidEmailAddress;

        return new EmailAddress(emailAddress);
    }

    private static bool IsValidEmail(string email)
    {
        // Define a regular expression for email addresses
        const string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        // Create a Regex object and check if the email matches the pattern
        Regex regex = new(pattern);
        return regex.IsMatch(email);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    //Need this for the Specification pattern and EF to know how to convert Value Object to string
    public static implicit operator string(EmailAddress emailAddress) => emailAddress.Value.ToLower();
}
