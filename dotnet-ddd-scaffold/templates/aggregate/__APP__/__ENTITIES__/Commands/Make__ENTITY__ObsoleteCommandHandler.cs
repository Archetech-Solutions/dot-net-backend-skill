using MediatR;
using __CORE__;
using __CORE__.__ENTITY__Aggregate;
using __CORE__.__ENTITY__Aggregate.Commands;
using __CORE__.__ENTITY__Aggregate.Specifications;
using __REPOSITORY_NS__;
using __SOLUTION__.Utilities.Result;

namespace __APP__.__ENTITIES__.Commands;

public sealed class Make__ENTITY__ObsoleteCommandHandler(__REPOSITORY__<__ENTITY__> __ENTITYCAMEL__Repository) : IRequestHandler<Make__ENTITY__ObsoleteCommand, Result<long>>
{
    private readonly __REPOSITORY__<__ENTITY__> ___ENTITYCAMEL__Repository = __ENTITYCAMEL__Repository;

    public async Task<Result<long>> Handle(Make__ENTITY__ObsoleteCommand request, CancellationToken cancellationToken)
    {
        var __ENTITYCAMEL__ = await ___ENTITYCAMEL__Repository.FirstOrDefaultAsync(new __ENTITY__ByIdSpec(request.Id), cancellationToken).ConfigureAwait(true);
        if (__ENTITYCAMEL__ is null)
            return Errors.__ENTITY__.IdDoesNotExist(request.Id);

        __ENTITYCAMEL__.MakeObsolete();

        await ___ENTITYCAMEL__Repository.UpdateAsync(__ENTITYCAMEL__, cancellationToken).ConfigureAwait(true);
        return __ENTITYCAMEL__.Id;
    }
}
