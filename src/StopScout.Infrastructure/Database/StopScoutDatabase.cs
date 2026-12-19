using SQLite;
using StopScout.Application;

namespace StopScout.Infrastructure.Database;

/// <summary>Opens the SQLite file on first use and turns its failures into <see cref="StorageException"/>.</summary>
public sealed class StopScoutDatabase : IAsyncDisposable
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _creating = new(1, 1);
    private bool _hasTables;

    public StopScoutDatabase(DatabaseOptions options)
    {
        _connection = new SQLiteAsyncConnection(options.Path);
    }

    internal async Task<T> RunAsync<T>(Func<SQLiteAsyncConnection, Task<T>> operation)
    {
        try
        {
            await CreateTablesAsync();
            return await operation(_connection);
        }
        catch (SQLiteException ex)
        {
            throw new StorageException("The local database failed.", ex);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.CloseAsync();
        _creating.Dispose();
    }

    private async Task CreateTablesAsync()
    {
        await _creating.WaitAsync();
        try
        {
            if (!_hasTables)
            {
                await _connection.CreateTableAsync<UserRow>();
                await _connection.CreateTableAsync<FavoriteRow>();
                _hasTables = true;
            }
        }
        finally
        {
            _creating.Release();
        }
    }
}
