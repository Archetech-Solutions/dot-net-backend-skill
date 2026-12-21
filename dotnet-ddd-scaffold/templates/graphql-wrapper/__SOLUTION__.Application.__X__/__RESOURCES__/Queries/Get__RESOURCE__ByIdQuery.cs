using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Application.__X__.__RESOURCES__.Queries;

public sealed class Get__RESOURCE__ByIdQuery : QueryBase<Get__RESOURCE__ByIdQueryResponse>
{
    public long Id { get; private set; }

    public static Get__RESOURCE__ByIdQuery Create(long id)
        => new Get__RESOURCE__ByIdQuery { Id = id };
}
