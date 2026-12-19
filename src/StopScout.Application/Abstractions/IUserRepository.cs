using StopScout.Domain.Entities;

namespace StopScout.Application.Abstractions;

public interface IUserRepository
{
    /// <summary>Ignores letter case.</summary>
    /// <exception cref="StorageException">The database failed.</exception>
    Task<User?> FindByUsernameAsync(string username);

    /// <exception cref="StorageException">The database failed.</exception>
    Task<User?> FindByIdAsync(string userId);

    /// <returns><c>false</c> when the username is already taken.</returns>
    /// <exception cref="StorageException">The database failed.</exception>
    Task<bool> TryAddAsync(User user);
}
