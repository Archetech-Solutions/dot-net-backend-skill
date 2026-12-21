using __SOLUTION__.SharedKernel;

namespace __CORE__.__ENTITY__Aggregate.Commands;

public class Update__ENTITY__Command : CommandBase<long>
{
    public long Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public static Update__ENTITY__Command Create(long id, string name)
        => new Update__ENTITY__Command { Id = id, Name = name };
}
