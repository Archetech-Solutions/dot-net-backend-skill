using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserByEmailQueryHandler(IUserRepository repository) : IRequestHandler<GetUserByEmailQuery, Result<GetUserByEmailQueryResponse>>
{
    public async Task<Result<GetUserByEmailQueryResponse>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUserByEmailAsync(request.EmailAddress, cancellationToken);

        Guard.Against.Null(user);

        var response = new GetUserByEmailQueryResponse()
        {
            User = Mappings.Users.ConvertToUserRecord(user).First()
        };

        return response;
    }

}
