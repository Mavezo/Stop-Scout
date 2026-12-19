using StopScout.Application;
using StopScout.Domain.Entities;

namespace StopScout.Tests.Infrastructure;

public sealed class SqliteRepositoriesTests
{
    [Fact]
    public async Task User_SurvivesReopeningTheDatabase()
    {
        await using var database = new TestDatabase();
        var user = new User { Username = "Łukasz", PasswordHash = "hash" };

        Assert.True(await database.Users.TryAddAsync(user));
        await database.ReopenAsync();

        var found = await database.Users.FindByIdAsync(user.Id);
        Assert.Equal("Łukasz", found?.Username);
        Assert.Equal("hash", found?.PasswordHash);
    }

    [Theory]
    [InlineData("łukasz")]
    [InlineData("ŁUKASZ")]
    public async Task Username_IgnoresCaseOfPolishLetters(string other)
    {
        await using var database = new TestDatabase();
        await database.Users.TryAddAsync(new User { Username = "Łukasz", PasswordHash = "hash" });

        Assert.NotNull(await database.Users.FindByUsernameAsync(other));
        Assert.False(await database.Users.TryAddAsync(new User { Username = other, PasswordHash = "hash" }));
    }

    [Fact]
    public async Task Favorites_BelongToTheirUserAndAreNotDuplicated()
    {
        await using var database = new TestDatabase();
        var favorite = new FavoriteStop { UserId = "anna", StopId = 2001 };

        await database.Favorites.AddAsync(favorite);
        await database.Favorites.AddAsync(favorite);
        await database.Favorites.AddAsync(new FavoriteStop { UserId = "anna", StopId = 2002 });
        await database.Favorites.AddAsync(new FavoriteStop { UserId = "jan", StopId = 2001 });
        await database.Favorites.RemoveAsync(new FavoriteStop { UserId = "jan", StopId = 2001 });

        var saved = await database.Favorites.GetForUserAsync("anna");
        Assert.Equal([2001, 2002], saved.Select(stop => stop.StopId).Order());
        Assert.Empty(await database.Favorites.GetForUserAsync("jan"));
    }

    [Fact]
    public async Task FailedWrite_IsReportedAsStorageException()
    {
        await using var database = new TestDatabase();
        await database.RefuseFavoriteChangesAsync();

        await Assert.ThrowsAsync<StorageException>(() =>
            database.Favorites.AddAsync(new FavoriteStop { UserId = "anna", StopId = 2001 }));
    }
}
