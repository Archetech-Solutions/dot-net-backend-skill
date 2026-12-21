using Ardalis.Specification.EntityFrameworkCore;
using __SOLUTION__.SharedKernel.Interfaces.Repositories;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.Infrastructure.__X__.Data;

namespace __SOLUTION__.Infrastructure.__X__;

public class Ef__XID__Repository<T>(__XID__DbContext dbContext) : RepositoryBase<T>(dbContext), IReadRepository<T>,
    IRepository<T>, I__XID__ReadRepository<T>, I__XID__Repository<T>
    where T : class, IAggregateRoot;
