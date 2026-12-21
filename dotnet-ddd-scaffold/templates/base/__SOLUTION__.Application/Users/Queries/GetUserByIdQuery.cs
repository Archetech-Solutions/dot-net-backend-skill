using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserByIdQuery : QueryBase<GetUserByIdQueryResponse>
{
    public int Id { get; private set; }
    public static GetUserByIdQuery Create(int id)
    {
        return new GetUserByIdQuery() { Id = id };
    }
}
