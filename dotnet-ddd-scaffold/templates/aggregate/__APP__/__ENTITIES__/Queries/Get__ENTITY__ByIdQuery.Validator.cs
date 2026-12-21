using FluentValidation;

namespace __APP__.__ENTITIES__.Queries;

public sealed class Get__ENTITY__ByIdQueryValidator : AbstractValidator<Get__ENTITY__ByIdQuery>
{
    public Get__ENTITY__ByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
