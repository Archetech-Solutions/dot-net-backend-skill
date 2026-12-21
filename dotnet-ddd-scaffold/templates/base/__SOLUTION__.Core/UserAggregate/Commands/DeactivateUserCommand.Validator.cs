using FluentValidation;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
