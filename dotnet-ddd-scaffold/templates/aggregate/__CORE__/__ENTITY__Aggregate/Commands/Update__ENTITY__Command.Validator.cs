using FluentValidation;

namespace __CORE__.__ENTITY__Aggregate.Commands;

public class Update__ENTITY__CommandValidator : AbstractValidator<Update__ENTITY__Command>
{
    public Update__ENTITY__CommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
