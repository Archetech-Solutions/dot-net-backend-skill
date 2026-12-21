using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.Commands;
using __SOLUTION__.Core.UserAggregate.Services;
using __SOLUTION__.Core.UserAggregate.Specifications;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Commands;

internal sealed class UpdateUserCommandHandler(IRepository<User> userRepository) : IRequestHandler<UpdateUserCommand, Result<long>>
{
    public async Task<Result<long>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var userByIdSpec = new UserByIdWithAccessSpec(request.Id);
        var user = await userRepository.FirstOrDefaultAsync(userByIdSpec, cancellationToken);
        Guard.Against.Null(user);


        var uniquenessResult = await ValidateUserUniquenessAsync(user, request, cancellationToken);
        if (uniquenessResult.IsError)
            return uniquenessResult.Errors;

        var validateBusinessReferenceDataResult = await ValidateReferenceData(request, cancellationToken);
        if (validateBusinessReferenceDataResult.IsError)
            return validateBusinessReferenceDataResult.Errors;


        var updateResult = user.UpdateBasicInfo(request.DisplayName, request.EmailAddress);

        if (updateResult.IsError)
            return updateResult.Errors;

        //Update Roles
        var roles = request.Roles.Select(x => Role.AllRoles.First(r => r.Id == x)).ToList();
        user.UpdateRoles(roles);

        await userRepository.UpdateAsync(user, cancellationToken);

        return request.Id;
    }

    private async Task<Result<Success>> ValidateUserUniquenessAsync(User user, UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var userByEmailSpec = new UserByEmailWithAccessSpec(request.EmailAddress);
        var existingUsersWithEmailAddress = await userRepository.ListAsync(userByEmailSpec, cancellationToken);

        var emailResult = Validation.CheckExistingUserForEmailUniqueness(user, request.EmailAddress, existingUsersWithEmailAddress);
        if (emailResult.IsError)
            return emailResult.Errors;

        return Result.Success;
    }
    private async Task<Result<Success>> ValidateReferenceData(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Roles already validated in UpdateUserCommand.Validator

        

        return Result.Success;
    }
}
