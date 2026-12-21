using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class UpdateUserCommand : CommandBase<long>
{
    public long Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public List<int> Roles { get; set; } = new();

    public static UpdateUserCommand Create(long id, string displayName, string emailAddress, List<int> roles)
    {
        return new UpdateUserCommand
        {
            Id = id,
            DisplayName = displayName,
            EmailAddress = emailAddress,
            Roles = roles,
        };
    }
}
