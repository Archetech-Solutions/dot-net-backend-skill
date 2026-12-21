using MediatR;
using __CORE__;
using __CORE__.__ENTITY__Aggregate;
using __CORE__.__ENTITY__Aggregate.Commands;
using __CORE__.__ENTITY__Aggregate.Specifications;
using __REPOSITORY_NS__;
using __SOLUTION__.Utilities.Result;

namespace __APP__.__ENTITIES__.Commands;

public sealed class Update__ENTITY__CommandHandler(__REPOSITORY__<__ENTITY__> __ENTITYCAMEL__Repository) : IRequestHandler<Update__ENTITY__Command, Result<long>>
{
    private readonly __REPOSITORY__<__ENTITY__> ___ENTITYCAMEL__Repository = __ENTITYCAMEL__Repository;

    public async Task<Result<long>> Handle(Update__ENTITY__Command request, CancellationToken cancellationToken)
    {
        var existingValue = await ___ENTITYCAMEL__Repository.FirstOrDefaultAsync(new __ENTITY__ByIdSpec(request.Id), cancellationToken).ConfigureAwait(true);
        if (existingValue is null)
            return Errors.__ENTITY__.IdDoesNotExist(request.Id);

        var duplicate = await ___ENTITYCAMEL__Repository.FirstOrDefaultAsync(new __ENTITY__ByNameSpec(request.Name), cancellationToken).ConfigureAwait(true);
        if (duplicate is not null && duplicate.Id != request.Id)
            return Errors.__ENTITY__.DuplicateName(request.Name);

        var updateResult = existingValue.Update(request.Name);
        if (updateResult.IsError)
            return updateResult.Errors;

        await ___ENTITYCAMEL__Repository.UpdateAsync(existingValue, cancellationToken).ConfigureAwait(true);
        return existingValue.Id;
    }
}
