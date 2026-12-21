using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserListQuery : QueryBase<GetUserListQueryResponse>
{
    public static GetUserListQuery Create()
    {
        return new GetUserListQuery();
    }
}
