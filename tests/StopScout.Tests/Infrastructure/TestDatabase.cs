using SQLite;
using StopScout.Infrastructure.Database;
using StopScout.Infrastructure.Repositories;

namespace StopScout.Tests.Infrastructure;

/// <summary>A real SQLite file, deleted afterwards.</summary>
internal sealed class TestDatabase : IAsyncDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"stopscout-{Guid.NewGuid():N}.db");
    private StopScoutDatabase _database;

    public TestDatabase()
    {
        _database = new StopScoutDatabase(new DatabaseOptions { Path = _path });
    }

    public SqliteUserRepository Users => new(_database);

    public SqliteFavoriteRepository Favorites => new(_database);

    /// <summary>Closes the file and opens it again, as a restart of the app would.</summary>
    public async Task ReopenAsync()
    {
        await _database.DisposeAsync();
        _database = new StopScoutDatabase(new DatabaseOptions { Path = _path });
    }

    /// <summary>Makes every later write to the favourites fail inside SQLite.</summary>
    public async Task RefuseFavoriteChangesAsync()
    {
        await Favorites.GetForUserAsync("creates the tables");
        await ExecuteAsync("CREATE TRIGGER refuse_insert BEFORE INSERT ON favorites BEGIN SELECT RAISE(ABORT, 'refused'); END");
        await ExecuteAsync("CREATE TRIGGER refuse_delete BEFORE DELETE ON favorites BEGIN SELECT RAISE(ABORT, 'refused'); END");
    }

    public async ValueTask DisposeAsync()
    {
        await _database.DisposeAsync();
        File.Delete(_path);
    }

    private async Task ExecuteAsync(string sql)
    {
        var connection = new SQLiteAsyncConnection(_path, storeDateTimeAsTicks: true);
        await connection.ExecuteAsync(sql);
        await connection.CloseAsync();
    }
}
