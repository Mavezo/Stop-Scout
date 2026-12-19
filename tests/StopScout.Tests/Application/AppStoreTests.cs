using System.Threading.Channels;
using StopScout.Application;
using StopScout.Application.Abstractions;
using StopScout.Application.State;
using StopScout.Domain.Entities;
using StopScout.Tests.Infrastructure;

namespace StopScout.Tests.Application;

public sealed class AppStoreTests
{
    private const int StopId = 2001;

    private static readonly User Anna = new() { Id = "anna", Username = "Anna", PasswordHash = "hash" };

    [Fact]
    public async Task Toggle_ShowsChangeBeforeItIsSaved()
    {
        var favorites = new SlowFavorites();
        var store = await SignedInAsync(favorites);
        var changes = 0;
        store.Changed += (_, _) => changes++;

        var saving = store.ToggleFavoriteAsync(StopId);

        Assert.False(saving.IsCompleted);
        Assert.Contains(StopId, store.State.FavoriteStopIds);
        Assert.Equal(1, changes);

        favorites.Finish();
        await saving;
        Assert.Contains(StopId, store.State.FavoriteStopIds);
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task Toggle_FailedAdd_IsRolledBack()
    {
        var favorites = new SlowFavorites();
        var store = await SignedInAsync(favorites);

        var saving = store.ToggleFavoriteAsync(StopId);
        Assert.Contains(StopId, store.State.FavoriteStopIds);
        favorites.Fail();

        await Assert.ThrowsAsync<StorageException>(() => saving);
        Assert.DoesNotContain(StopId, store.State.FavoriteStopIds);
    }

    [Fact]
    public async Task Toggle_FailedRemovalInSqlite_BringsStopBack()
    {
        await using var database = new TestDatabase();
        await database.Favorites.AddAsync(new FavoriteStop { UserId = Anna.Id, StopId = StopId });
        await database.RefuseFavoriteChangesAsync();
        var store = new AppStore(database.Users, database.Favorites, new FakeSession());
        await store.SignInAsync(Anna);
        var shown = new List<bool>();
        store.Changed += (_, _) => shown.Add(store.State.FavoriteStopIds.Contains(StopId));

        await Assert.ThrowsAsync<StorageException>(() => store.ToggleFavoriteAsync(StopId));

        Assert.Equal([false, true], shown);
    }

    [Fact]
    public async Task Toggle_RollbackKeepsOtherFavorites()
    {
        var favorites = new SlowFavorites();
        var store = await SignedInAsync(favorites);

        var first = store.ToggleFavoriteAsync(StopId);
        var second = store.ToggleFavoriteAsync(2002);
        favorites.Fail();
        await Assert.ThrowsAsync<StorageException>(() => first);
        favorites.Finish();
        await second;

        Assert.Equal([2002], store.State.FavoriteStopIds);
    }

    [Fact]
    public async Task Toggle_TappedTwiceQuickly_EndsWhereItStarted()
    {
        var favorites = new SlowFavorites();
        var store = await SignedInAsync(favorites);

        var first = store.ToggleFavoriteAsync(StopId);
        var second = store.ToggleFavoriteAsync(StopId);
        Assert.DoesNotContain(StopId, store.State.FavoriteStopIds);

        favorites.Finish();
        await first;
        favorites.Finish();
        await second;

        Assert.DoesNotContain(StopId, store.State.FavoriteStopIds);
        Assert.Empty(favorites.Saved);
    }

    [Fact]
    public async Task Toggle_FailureAfterSignOut_DoesNotTouchTheNewState()
    {
        var favorites = new SlowFavorites();
        var store = await SignedInAsync(favorites);

        var saving = store.ToggleFavoriteAsync(StopId);
        store.SignOut();
        favorites.Fail();

        await Assert.ThrowsAsync<StorageException>(() => saving);
        Assert.Same(AppState.SignedOut, store.State);
    }

    [Fact]
    public async Task Session_IsRestoredWithFavoritesUntilSignOut()
    {
        await using var database = new TestDatabase();
        await database.Users.TryAddAsync(Anna);
        var session = new FakeSession();
        var store = new AppStore(database.Users, database.Favorites, session);
        await store.SignInAsync(Anna);
        await store.ToggleFavoriteAsync(StopId);
        await database.ReopenAsync();

        var restarted = new AppStore(database.Users, database.Favorites, session);
        await restarted.RestoreSessionAsync();
        Assert.Equal("Anna", restarted.State.Account?.Username);
        Assert.Equal([StopId], restarted.State.FavoriteStopIds);

        restarted.SignOut();
        var signedOut = new AppStore(database.Users, database.Favorites, session);
        await signedOut.RestoreSessionAsync();
        Assert.False(signedOut.State.IsSignedIn);
    }

    private static async Task<AppStore> SignedInAsync(IFavoriteRepository favorites)
    {
        var store = new AppStore(new NoUsers(), favorites, new FakeSession());
        await store.SignInAsync(Anna);
        return store;
    }

    /// <summary>Each write waits until the test decides its fate. Decisions queue up, in case they come first.</summary>
    private sealed class SlowFavorites : IFavoriteRepository
    {
        private readonly Channel<bool> _outcomes = Channel.CreateUnbounded<bool>();

        public HashSet<int> Saved { get; } = [];

        public void Finish() => _outcomes.Writer.TryWrite(true);

        public void Fail() => _outcomes.Writer.TryWrite(false);

        public Task<IReadOnlyList<FavoriteStop>> GetForUserAsync(string userId) =>
            Task.FromResult<IReadOnlyList<FavoriteStop>>([]);

        public async Task AddAsync(FavoriteStop favorite)
        {
            await WriteAsync();
            Saved.Add(favorite.StopId);
        }

        public async Task RemoveAsync(FavoriteStop favorite)
        {
            await WriteAsync();
            Saved.Remove(favorite.StopId);
        }

        private async Task WriteAsync()
        {
            if (!await _outcomes.Reader.ReadAsync())
            {
                throw new StorageException("disk full");
            }
        }
    }

    private sealed class FakeSession : ISessionStorage
    {
        private string? _userId;

        public Task<string?> GetUserIdAsync() => Task.FromResult(_userId);

        public Task SaveUserIdAsync(string userId)
        {
            _userId = userId;
            return Task.CompletedTask;
        }

        public void Clear() => _userId = null;
    }

    private sealed class NoUsers : IUserRepository
    {
        public Task<User?> FindByUsernameAsync(string username) => Task.FromResult<User?>(null);

        public Task<User?> FindByIdAsync(string userId) => Task.FromResult<User?>(null);

        public Task<bool> TryAddAsync(User user) => Task.FromResult(false);
    }
}
