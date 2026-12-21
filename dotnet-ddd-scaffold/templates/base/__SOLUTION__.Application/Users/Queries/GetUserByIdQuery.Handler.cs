using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Queries;

public sealed class GetUserByIdQueryHandler(IUserRepository repository) : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdQueryResponse>>
{
    private readonly IUserRepository _repository = repository;

    public async Task<Result<GetUserByIdQueryResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetUserByIdAsync(request.Id, cancellationToken);

        Guard.Against.Null(user);

        var response = new GetUserByIdQueryResponse()
        {
            User = Mappings.Users.ConvertToUserRecord(user).First()
        };

        return response;
    }
}
