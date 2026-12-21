using FluentValidation;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{


    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.DisplayName).MinimumLength(1).MaximumLength(255);
        RuleFor(x => x.EmailAddress).MinimumLength(1).MaximumLength(255);
        RuleFor(x => x.EmailAddress).EmailAddress();
        RuleFor(x => x.Roles).Must(roles => roles.All(r => Role.AllRoles.Count(y => y.Id == r) == 1))
            .WithMessage("Invalid Role");
    }
}
