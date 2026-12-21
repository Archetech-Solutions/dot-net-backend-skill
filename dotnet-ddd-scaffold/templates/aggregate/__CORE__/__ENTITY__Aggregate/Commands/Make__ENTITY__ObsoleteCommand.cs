using __SOLUTION__.SharedKernel;

namespace __CORE__.__ENTITY__Aggregate.Commands;

public class Make__ENTITY__ObsoleteCommand : CommandBase<long>
{
    public long Id { get; private set; }

    public static Make__ENTITY__ObsoleteCommand Create(long id)
        => new Make__ENTITY__ObsoleteCommand { Id = id };
}
