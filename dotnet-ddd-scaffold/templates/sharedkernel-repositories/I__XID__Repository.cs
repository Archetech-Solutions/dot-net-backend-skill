using Ardalis.Specification;

namespace __SOLUTION__.SharedKernel.Interfaces.Repositories;

public interface I__XID__Repository<T> : IRepositoryBase<T> where T : class, IAggregateRoot
{
}
