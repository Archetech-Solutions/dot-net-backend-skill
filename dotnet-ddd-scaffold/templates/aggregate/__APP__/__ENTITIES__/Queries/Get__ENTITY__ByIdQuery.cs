using __SOLUTION__.SharedKernel;

namespace __APP__.__ENTITIES__.Queries;

public sealed class Get__ENTITY__ByIdQuery : QueryBase<Get__ENTITY__ByIdQueryResponse>
{
    public long Id { get; private set; }

    public static Get__ENTITY__ByIdQuery Create(long id)
        => new Get__ENTITY__ByIdQuery { Id = id };
}
