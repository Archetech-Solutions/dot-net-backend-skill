using Ardalis.Specification;

namespace __SOLUTION__.SharedKernel.Interfaces.Repositories;

public interface I__XID__ReadRepository<T> : IReadRepositoryBase<T> where T : class, IAggregateRoot
{
}
