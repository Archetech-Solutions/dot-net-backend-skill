using MediatR;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.SharedKernel;

public abstract class QueryBase<TResult> : IRequest<Result<TResult>> where TResult : class
{
}
