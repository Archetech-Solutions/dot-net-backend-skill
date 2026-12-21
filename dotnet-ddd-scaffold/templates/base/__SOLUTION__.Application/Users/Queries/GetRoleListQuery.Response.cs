namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetRoleListQueryResponse
{
    public List<RoleRecord> Roles { get; set; } = new();

    public static GetRoleListQueryResponse Create()
    {
        return new GetRoleListQueryResponse();
    }
}
