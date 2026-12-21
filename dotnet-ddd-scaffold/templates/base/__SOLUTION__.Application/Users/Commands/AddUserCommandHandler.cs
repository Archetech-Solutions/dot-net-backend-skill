using MediatR;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.Commands;
using __SOLUTION__.Core.UserAggregate.Services;
using __SOLUTION__.Core.UserAggregate.Specifications;
using __SOLUTION__.Core.UserAggregate.ValueObjects;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Commands;

internal sealed class AddUserCommandHandler(IMediator mediator, IRepository<User> userRepository) : IRequestHandler<AddUserCommand, Result<long>>
{
    public async Task<Result<long>> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        var userByEmailSpec = new UserByEmailWithAccessSpec(request.EmailAddress);
        var existingUser = await userRepository.FirstOrDefaultAsync(userByEmailSpec, cancellationToken);
        if (existingUser != null && !existingUser.IsActive)
            return await ReactivateExistingUserAsync(request, existingUser, cancellationToken);
        else
            return await AddNewUserAsync(request, cancellationToken);
    }

    private async Task<Result<long>> ReactivateExistingUserAsync(AddUserCommand request, User existingUser, CancellationToken cancellationToken)
    {
        //Reactivate user 
        existingUser.ReactivateUser();
        await userRepository.UpdateAsync(existingUser, cancellationToken);

        //Update user
        var command = UpdateUserCommand.Create(existingUser.Id, request.DisplayName, request.EmailAddress, request.Roles);

        return await mediator.Send(command);
    }
    private async Task<Result<long>> AddNewUserAsync(AddUserCommand request, CancellationToken cancellationToken)
    {
        var uniquenessResult = await ValidateUserUniquenessAsync(request, cancellationToken);
        if (uniquenessResult.IsError)
            return uniquenessResult.Errors;

        var validateBusinessReferenceDataResult = await ValidateReferenceData(request, cancellationToken);
        if (validateBusinessReferenceDataResult.IsError)
            return validateBusinessReferenceDataResult.Errors;

        var roles = request.Roles.Select(x => Role.AllRoles.First(r => r.Id == x)).ToList();
        var emailAddressResult = EmailAddress.Create(request.EmailAddress);

        if (emailAddressResult.IsError)
            return emailAddressResult.Errors;

        var newUser = User.Create(request.DisplayName, emailAddressResult.Value, roles, request.ExternalId).Value;
        
        await userRepository.AddAsync(newUser, cancellationToken);
        return newUser.Id;
    }

    private async Task<Result<Success>> ValidateUserUniquenessAsync(AddUserCommand request, CancellationToken cancellationToken)
    {
        var userByEmailSpec = new UserByEmailWithAccessSpec(request.EmailAddress);
        var existingUsersWithEmailAddress = await userRepository.ListAsync(userByEmailSpec, cancellationToken);

        var emailResult = Validation.CheckNewUserForEmailUniqueness(request.EmailAddress, existingUsersWithEmailAddress);
        if (emailResult.IsError)
            return emailResult.Errors;

        var userByExternalIdSpec = new UserByExternalIdWithAccessSpec(request.ExternalId);
        var existingUsersWithExternalId = await userRepository.ListAsync(userByExternalIdSpec, cancellationToken);

        var externalIdResult = Validation.CheckNewUserForExternalIdUniqueness(request.ExternalId, existingUsersWithExternalId);
        if (externalIdResult.IsError)
            return externalIdResult.Errors;

        return Result.Success;
    }
    private async Task<Result<Success>> ValidateReferenceData(AddUserCommand request, CancellationToken cancellationToken)
    {
        // Roles already validated in UpdateUserCommand.Validator


        return Result.Success;
    }

}
