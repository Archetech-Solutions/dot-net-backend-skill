using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserByEmailQuery : QueryBase<GetUserByEmailQueryResponse>
{
    public string EmailAddress { get; private set; } = string.Empty;
    public static GetUserByEmailQuery Create(string emailAddress)
    {
        return new GetUserByEmailQuery() { EmailAddress = emailAddress };
    }
}
