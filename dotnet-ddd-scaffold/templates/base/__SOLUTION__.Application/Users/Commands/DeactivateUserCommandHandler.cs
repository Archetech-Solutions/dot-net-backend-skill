using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.Commands;
using __SOLUTION__.Core.UserAggregate.Specifications;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Commands;

internal sealed class DeactivateUserCommandHandler(IRepository<User> userRepository) : IRequestHandler<DeactivateUserCommand, Result<long>>
{
    public async Task<Result<long>> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var userByIdSpec = new UserByIdWithAccessSpec(request.Id);
        var user = await userRepository.FirstOrDefaultAsync(userByIdSpec, cancellationToken);
        Guard.Against.Null(user);
        user.DeactivateUser();

        await userRepository.UpdateAsync(user, cancellationToken);

        return request.Id;
    }
}
