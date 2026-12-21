using __SOLUTION__.Infrastructure.Data.Models.Users;

namespace __SOLUTION__.Infrastructure.Data.Interfaces;

public interface IUserRepository
{
    public Task<List<UserIncludeRole>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

    public Task<List<UserIncludeRole>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

    public Task<List<UserIncludeRole>> GetUserByEmailAsync(string emailAddress, CancellationToken cancellationToken = default);
}
