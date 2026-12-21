using MediatR;
using __CORE__;
using __CORE__.__ENTITY__Aggregate;
using __CORE__.__ENTITY__Aggregate.Specifications;
using __REPOSITORY_NS__;
using __SOLUTION__.Utilities.Result;

namespace __APP__.__ENTITIES__.Queries;

public sealed class Get__ENTITY__ByIdQueryHandler(__READREPOSITORY__<__ENTITY__> __ENTITYCAMEL__Repository) : IRequestHandler<Get__ENTITY__ByIdQuery, Result<Get__ENTITY__ByIdQueryResponse>>
{
    private readonly __READREPOSITORY__<__ENTITY__> ___ENTITYCAMEL__Repository = __ENTITYCAMEL__Repository;

    public async Task<Result<Get__ENTITY__ByIdQueryResponse>> Handle(Get__ENTITY__ByIdQuery request, CancellationToken cancellationToken)
    {
        var __ENTITYCAMEL__ = await ___ENTITYCAMEL__Repository.FirstOrDefaultAsync(new __ENTITY__ByIdSpec(request.Id), cancellationToken).ConfigureAwait(true);
        if (__ENTITYCAMEL__ is null)
            return Errors.__ENTITY__.IdDoesNotExist(request.Id);

        return new Get__ENTITY__ByIdQueryResponse
        {
            __ENTITY__ = Mappings.__ENTITY__.To__ENTITY__Record(__ENTITYCAMEL__)
        };
    }
}
