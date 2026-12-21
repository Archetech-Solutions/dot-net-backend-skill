using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserListQueryHandler(IUserRepository repository)
    : IRequestHandler<GetUserListQuery, Result<GetUserListQueryResponse>>
{
    public async Task<Result<GetUserListQueryResponse>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
    {

        var user = await repository.GetActiveUsersAsync(cancellationToken);
        
        var response = new GetUserListQueryResponse()
        {
            Users = Mappings.Users.ConvertToUserRecord(user)
        };

        return response;
    }


}
