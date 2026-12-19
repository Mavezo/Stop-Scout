using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Infrastructure.Database;

namespace StopScout.Infrastructure.Repositories;

public sealed class SqliteFavoriteRepository : IFavoriteRepository
{
    private readonly StopScoutDatabase _database;

    public SqliteFavoriteRepository(StopScoutDatabase database)
    {
        _database = database;
    }

    public async Task<IReadOnlyList<FavoriteStop>> GetForUserAsync(string userId)
    {
        var rows = await _database.RunAsync(connection =>
            connection.Table<FavoriteRow>().Where(row => row.UserId == userId).ToListAsync());

        return rows.Select(row => new FavoriteStop { UserId = row.UserId, StopId = row.StopId }).ToList();
    }

    public Task AddAsync(FavoriteStop favorite) =>
        _database.RunAsync(connection =>
            connection.ExecuteAsync(
                "INSERT OR IGNORE INTO favorites (UserId, StopId) VALUES (?, ?)",
                favorite.UserId,
                favorite.StopId));

    public Task RemoveAsync(FavoriteStop favorite) =>
        _database.RunAsync(connection =>
            connection.Table<FavoriteRow>()
                .DeleteAsync(row => row.UserId == favorite.UserId && row.StopId == favorite.StopId));
}
