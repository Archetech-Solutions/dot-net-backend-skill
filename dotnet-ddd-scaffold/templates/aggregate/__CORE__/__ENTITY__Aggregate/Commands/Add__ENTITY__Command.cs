using __SOLUTION__.SharedKernel;

namespace __CORE__.__ENTITY__Aggregate.Commands;

public class Add__ENTITY__Command : CommandBase<long>
{
    public string Name { get; set; } = string.Empty;

    public static Add__ENTITY__Command Create(string name)
        => new Add__ENTITY__Command { Name = name };
}
