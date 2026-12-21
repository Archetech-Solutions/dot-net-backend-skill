using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Infrastructure.Data.Models.Users;
using __SOLUTION__.Core.UserAggregate;

namespace __SOLUTION__.Infrastructure.Data.Repositories;

public class UserRepository(AppDbContext dbContext) : EfRepository<User>(dbContext), IUserRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    /// <inheritdoc />
    public async Task<List<UserIncludeRole>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserIncludeRole
            .Where(x => x.IsActive == true)
            .OrderBy(x => x.DisplayName)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<UserIncludeRole>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserIncludeRole
            .Where(x => x.Id == id)
            .OrderBy(x => x.DisplayName)
            .ToListAsync(cancellationToken);
    }
    /// <inheritdoc />
    public async Task<List<UserIncludeRole>> GetUserByEmailAsync(string emailAddress, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrEmpty(emailAddress);
        return await _dbContext.UserIncludeRole
            .Where(x => x.EmailAddress == emailAddress.ToString())
            .OrderBy(x => x.DisplayName)
            .ToListAsync(cancellationToken);
    }
}
