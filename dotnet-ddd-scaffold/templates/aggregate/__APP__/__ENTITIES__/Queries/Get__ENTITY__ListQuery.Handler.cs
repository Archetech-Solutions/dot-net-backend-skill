using MediatR;
using __CORE__.__ENTITY__Aggregate;
using __CORE__.__ENTITY__Aggregate.Specifications;
using __REPOSITORY_NS__;
using __SOLUTION__.Utilities.Result;

namespace __APP__.__ENTITIES__.Queries;

public sealed class Get__ENTITY__ListQueryHandler(__READREPOSITORY__<__ENTITY__> __ENTITYCAMEL__Repository) : IRequestHandler<Get__ENTITY__ListQuery, Result<Get__ENTITY__ListQueryResponse>>
{
    private readonly __READREPOSITORY__<__ENTITY__> ___ENTITYCAMEL__Repository = __ENTITYCAMEL__Repository;

    public async Task<Result<Get__ENTITY__ListQueryResponse>> Handle(Get__ENTITY__ListQuery request, CancellationToken cancellationToken)
    {
        var __ENTITYCAMEL__List = await ___ENTITYCAMEL__Repository.ListAsync(new Active__ENTITIES__Spec(), cancellationToken).ConfigureAwait(true);

        return new Get__ENTITY__ListQueryResponse
        {
            __ENTITIES__ = Mappings.__ENTITY__.To__ENTITY__Records(__ENTITYCAMEL__List)
        };
    }
}
