namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;

public class UserRole
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public long RoleId { get; set; }
}