using SQLite;
using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Infrastructure.Database;

namespace StopScout.Infrastructure.Repositories;

public sealed class SqliteUserRepository : IUserRepository
{
    private readonly StopScoutDatabase _database;

    public SqliteUserRepository(StopScoutDatabase database)
    {
        _database = database;
    }

    public async Task<User?> FindByUsernameAsync(string username)
    {
        var key = KeyOf(username);
        return Map(await _database.RunAsync(connection =>
            connection.Table<UserRow>().FirstOrDefaultAsync(row => row.UsernameKey == key)));
    }

    public async Task<User?> FindByIdAsync(string userId) =>
        Map(await _database.RunAsync(connection =>
            connection.Table<UserRow>().FirstOrDefaultAsync(row => row.Id == userId)));

    public Task<bool> TryAddAsync(User user) =>
        _database.RunAsync(async connection =>
        {
            try
            {
                await connection.InsertAsync(new UserRow
                {
                    Id = user.Id,
                    Username = user.Username,
                    UsernameKey = KeyOf(user.Username),
                    PasswordHash = user.PasswordHash
                });
                return true;
            }
            catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
            {
                // The unique index decides, so two registrations cannot race past a separate check.
                return false;
            }
        });

    private static string KeyOf(string username) => username.ToUpperInvariant();

    private static User? Map(UserRow? row) => row is null
        ? null
        : new User { Id = row.Id, Username = row.Username, PasswordHash = row.PasswordHash };
}
