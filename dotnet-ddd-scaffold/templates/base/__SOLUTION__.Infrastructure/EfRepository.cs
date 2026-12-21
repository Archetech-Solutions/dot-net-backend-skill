using Ardalis.Specification.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.Data;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure;

public class EfRepository<T>(AppDbContext dbContext) : RepositoryBase<T>(dbContext), IReadRepository<T>, IRepository<T>
    where T : class, IAggregateRoot;
