using FluentValidation;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class AddUserCommandValidator : AbstractValidator<AddUserCommand>
{
    public AddUserCommandValidator()
    {
        RuleFor(x => x.ExternalId).NotEmpty();
        RuleFor(x => x.ExternalId).MaximumLength(50);
        RuleFor(x => x.DisplayName).MinimumLength(1).MaximumLength(255);
        RuleFor(x => x.EmailAddress).MinimumLength(1).MaximumLength(255);
        RuleFor(x => x.EmailAddress).EmailAddress();
        RuleFor(x => x.Roles).Must(roles => roles.All(r => Role.AllRoles.Count(y => y.Id == r) == 1))
                                 .WithMessage("Invalid Role");
    }
}
