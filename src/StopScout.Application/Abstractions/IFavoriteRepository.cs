using StopScout.Domain.Entities;

namespace StopScout.Application.Abstractions;

public interface IFavoriteRepository
{
    /// <exception cref="StorageException">The database failed.</exception>
    Task<IReadOnlyList<FavoriteStop>> GetForUserAsync(string userId);

    /// <exception cref="StorageException">The database failed.</exception>
    Task AddAsync(FavoriteStop favorite);

    /// <exception cref="StorageException">The database failed.</exception>
    Task RemoveAsync(FavoriteStop favorite);
}
