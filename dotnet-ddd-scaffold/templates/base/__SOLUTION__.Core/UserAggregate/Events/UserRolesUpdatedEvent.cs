using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Core.UserAggregate.Events;

public class UserRolesUpdatedEvent(string externalId, string emailAddress, List<Role> roles) : DomainEventBase
{
    public string ExternalId { get; } = externalId;
    public string EmailAddress { get; } = emailAddress;
    public List<Role> Roles { get; } = roles;
}
