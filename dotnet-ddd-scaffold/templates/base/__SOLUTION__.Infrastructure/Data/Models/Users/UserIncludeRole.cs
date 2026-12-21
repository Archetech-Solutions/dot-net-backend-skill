namespace __SOLUTION__.Infrastructure.Data.Models.Users;

public class UserIncludeRole
{
    public long Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset CreatedOn { get; set; }
    public string? ModifiedBy { get; set; } = string.Empty;
    public DateTimeOffset? ModifiedOn { get; set; }
    public long? RoleId { get; set; }
    public string? RoleName { get; set; } = string.Empty;
    public string? RoleValue { get; set; } = string.Empty;
}
