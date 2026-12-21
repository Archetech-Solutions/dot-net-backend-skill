using FluentValidation;

namespace __CORE__.__ENTITY__Aggregate.Commands;

public class Add__ENTITY__CommandValidator : AbstractValidator<Add__ENTITY__Command>
{
    public Add__ENTITY__CommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
