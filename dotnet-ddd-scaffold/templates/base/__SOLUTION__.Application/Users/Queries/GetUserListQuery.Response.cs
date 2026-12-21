namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserListQueryResponse
{
    public List<UserRecord> Users { get; set; } = new();
}
