using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetRoleListQuery : QueryBase<GetRoleListQueryResponse>
{
    public static GetRoleListQuery Create()
    {
        return new GetRoleListQuery();
    }
}
