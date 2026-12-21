using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Core.UserAggregate.Commands;

public class DeactivateUserCommand : CommandBase<long>
{
    public long Id { get; set; }

    public static DeactivateUserCommand Create(long id)
    {
        return new DeactivateUserCommand
        {
            Id = id
        };
    }
}
