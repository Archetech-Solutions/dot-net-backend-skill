using Ardalis.Specification;

namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IRepository<T> : IRepositoryBase<T> where T : class, IAggregateRoot
{
}
