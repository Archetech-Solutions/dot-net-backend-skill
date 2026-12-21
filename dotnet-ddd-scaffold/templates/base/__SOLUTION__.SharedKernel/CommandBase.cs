using MediatR;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.SharedKernel;

public abstract class CommandBase<T> : IRequest<Result<T>> where T : struct
{
}