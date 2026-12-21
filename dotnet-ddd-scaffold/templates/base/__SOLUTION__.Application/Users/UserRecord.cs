namespace __SOLUTION__.Application.Users;

public sealed record UserRecord(long Id, string DisplayName, string EmailAddress, List<UserRoleRecord> Roles, string CreatedBy, DateTimeOffset CreatedOn, string? ModifiedBy, DateTimeOffset? ModifiedOn);

public sealed record UserRoleRecord(long Id, string Name, string Value);
