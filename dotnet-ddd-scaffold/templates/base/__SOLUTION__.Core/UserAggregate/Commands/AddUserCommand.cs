using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class AddUserCommand : CommandBase<long>
{
    public string DisplayName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public List<int> Roles { get; set; } = new();

    public static AddUserCommand Create(string displayName, string emailAddress, string externalId, List<int> roles)
    {
        return new AddUserCommand
        {
            DisplayName = displayName,
            EmailAddress = emailAddress,
            ExternalId = externalId,
            Roles = roles,
        };
    }
}
