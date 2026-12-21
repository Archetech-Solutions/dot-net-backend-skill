using MediatR;
using __CORE__.__ENTITY__Aggregate;
using __CORE__.__ENTITY__Aggregate.Commands;
using __CORE__.__ENTITY__Aggregate.Services;
using __CORE__.__ENTITY__Aggregate.Specifications;
using __REPOSITORY_NS__;
using __SOLUTION__.Utilities.Result;

namespace __APP__.__ENTITIES__.Commands;

// Handlers orchestrate only: business rules live in the aggregate and its domain services.
public sealed class Add__ENTITY__CommandHandler(__REPOSITORY__<__ENTITY__> __ENTITYCAMEL__Repository) : IRequestHandler<Add__ENTITY__Command, Result<long>>
{
    private readonly __REPOSITORY__<__ENTITY__> ___ENTITYCAMEL__Repository = __ENTITYCAMEL__Repository;

    public async Task<Result<long>> Handle(Add__ENTITY__Command request, CancellationToken cancellationToken)
    {
        var __ENTITYCAMEL__ByNameSpec = new __ENTITY__ByNameSpec(request.Name);
        var existingValue = await ___ENTITYCAMEL__Repository.FirstOrDefaultAsync(__ENTITYCAMEL__ByNameSpec, cancellationToken).ConfigureAwait(true);

        var result = __ENTITY__Creation.CreateOrReactivate(request.Name, existingValue);

        return await result.MatchAsync(
            value => Persist__ENTITY__Async(value, cancellationToken),
            error => Task.FromResult((Result<long>)error)
        ).ConfigureAwait(true);
    }

    private async Task<Result<long>> Persist__ENTITY__Async(__ENTITY__ __ENTITYCAMEL__, CancellationToken cancellationToken)
    {
        if (__ENTITYCAMEL__.Id > 0)
        {
            await ___ENTITYCAMEL__Repository.SaveChangesAsync(cancellationToken).ConfigureAwait(true);
            return __ENTITYCAMEL__.Id;
        }

        await ___ENTITYCAMEL__Repository.AddAsync(__ENTITYCAMEL__, cancellationToken).ConfigureAwait(true);
        await ___ENTITYCAMEL__Repository.SaveChangesAsync(cancellationToken).ConfigureAwait(true);
        return __ENTITYCAMEL__.Id;
    }
}
