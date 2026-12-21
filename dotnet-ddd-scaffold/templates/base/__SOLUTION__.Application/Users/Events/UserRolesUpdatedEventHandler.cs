using Ardalis.GuardClauses;
using MediatR;
using Microsoft.Extensions.Logging;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.Events;
using __SOLUTION__.Core.UserAggregate.Specifications;
using __SOLUTION__.Infrastructure.IdentityProvider;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Application.Users.Events;

public sealed class UserRolesUpdatedEventHandler(IIdentityProvider identityProvider, IRepository<User> userRepository, ILogger<UserRolesUpdatedEvent> logger) : INotificationHandler<UserRolesUpdatedEvent>
{
    public async Task Handle(UserRolesUpdatedEvent notification, CancellationToken cancellationToken)
    {
        var userByExternalIdSpec = new UserByExternalIdWithAccessSpec(notification.ExternalId);
        var user = await userRepository.FirstOrDefaultAsync(userByExternalIdSpec, cancellationToken);
        Guard.Against.Null(user);

        var effectiveRoles = notification.Roles.ToList();

        var result = await identityProvider.SaveUserAsync(notification.ExternalId, notification.EmailAddress, effectiveRoles);

        if (result.IsError)
            logger.LogError("Failed to update user roles in Identity Provider. Email Address: {emailAddress} - External Id: {externalId} - Roles: {roles} ", notification.EmailAddress, notification.ExternalId, effectiveRoles.Select(x => x.Value));
        else
            logger.LogInformation("Update user roles in Identity Provider. Email Address: {emailAddress} - External Id: {externalId} - Roles: {roles} ", notification.EmailAddress, notification.ExternalId, effectiveRoles.Select(x => x.Value));
    }
}
