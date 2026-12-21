using MediatR;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.SharedKernel;

public abstract class CommandBaseWithResponse<T> : IRequest<Result<T>> where T : class
{
}