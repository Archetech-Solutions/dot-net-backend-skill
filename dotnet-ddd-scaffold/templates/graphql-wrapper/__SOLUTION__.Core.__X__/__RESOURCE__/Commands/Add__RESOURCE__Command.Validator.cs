using FluentValidation;

namespace __SOLUTION__.Core.__X__.__RESOURCE__.Commands;

public class Add__RESOURCE__CommandValidator : AbstractValidator<Add__RESOURCE__Command>
{
    public Add__RESOURCE__CommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();
    }
}
