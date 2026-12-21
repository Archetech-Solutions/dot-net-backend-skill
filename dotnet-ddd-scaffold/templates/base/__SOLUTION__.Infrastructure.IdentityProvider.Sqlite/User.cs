namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;

}
