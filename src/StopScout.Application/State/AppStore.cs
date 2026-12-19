using System.Collections.Immutable;
using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.State;

/// <summary>
/// Single source of truth for the session and the favourites. Screens read <see cref="State"/> and follow
/// <see cref="Changed"/>. Meant to be used from the UI thread, where the event is raised as well.
/// </summary>
public sealed class AppStore
{
    private readonly IUserRepository _users;
    private readonly IFavoriteRepository _favorites;
    private readonly ISessionStorage _session;

    // Writes run one at a time, so the database sees quick taps in the order they were made.
    private readonly SemaphoreSlim _writing = new(1, 1);

    /// <summary>Favourites known to be in the database. The state may be ahead of them.</summary>
    private ImmutableHashSet<int> _saved = [];

    public AppStore(IUserRepository users, IFavoriteRepository favorites, ISessionStorage session)
    {
        _users = users;
        _favorites = favorites;
        _session = session;
    }

    public event EventHandler? Changed;

    public AppState State { get; private set; } = AppState.SignedOut;

    /// <summary>Signs in the user of the previous launch, if any.</summary>
    /// <exception cref="StorageException">The database failed; nobody is signed in.</exception>
    public async Task RestoreSessionAsync()
    {
        if (await _session.GetUserIdAsync() is { } userId && await _users.FindByIdAsync(userId) is { } user)
        {
            await LoadAsync(user);
        }
    }

    /// <exception cref="StorageException">The favourites could not be read; nobody is signed in.</exception>
    public async Task SignInAsync(User user)
    {
        await LoadAsync(user);
        await _session.SaveUserIdAsync(user.Id);
    }

    public void SignOut()
    {
        _session.Clear();
        SetState(AppState.SignedOut);
    }

    /// <summary>
    /// Optimistic: the state changes before the first await, the database follows.
    /// If the write fails, the stop returns to what the database holds.
    /// </summary>
    /// <exception cref="StorageException">The change was not saved and has been rolled back.</exception>
    public async Task ToggleFavoriteAsync(int stopId)
    {
        var account = State.Account ?? throw new InvalidOperationException("Favourites need a signed-in user.");
        ShowFavorite(stopId, !State.FavoriteStopIds.Contains(stopId));

        await _writing.WaitAsync();
        try
        {
            // Later taps may have reversed this one while it waited, so the newest state is what gets saved.
            var isFavorite = State.FavoriteStopIds.Contains(stopId);
            if (State.Account != account || isFavorite == _saved.Contains(stopId))
            {
                return;
            }

            await SaveAsync(new FavoriteStop { UserId = account.Id, StopId = stopId }, isFavorite);
        }
        catch (StorageException)
        {
            if (State.Account == account)
            {
                ShowFavorite(stopId, _saved.Contains(stopId));
            }

            throw;
        }
        finally
        {
            _writing.Release();
        }
    }

    private async Task SaveAsync(FavoriteStop favorite, bool isFavorite)
    {
        if (isFavorite)
        {
            await _favorites.AddAsync(favorite);
        }
        else
        {
            await _favorites.RemoveAsync(favorite);
        }

        if (State.Account?.Id == favorite.UserId)
        {
            _saved = With(_saved, favorite.StopId, isFavorite);
        }
    }

    private async Task LoadAsync(User user)
    {
        await _writing.WaitAsync();
        try
        {
            var favorites = await _favorites.GetForUserAsync(user.Id);
            _saved = [.. favorites.Select(favorite => favorite.StopId)];
            SetState(new AppState(new Account(user.Id, user.Username), _saved));
        }
        finally
        {
            _writing.Release();
        }
    }

    private void ShowFavorite(int stopId, bool isFavorite) =>
        SetState(State with { FavoriteStopIds = With(State.FavoriteStopIds, stopId, isFavorite) });

    private void SetState(AppState state)
    {
        if (State != state)
        {
            State = state;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private static ImmutableHashSet<int> With(ImmutableHashSet<int> stopIds, int stopId, bool included) =>
        included ? stopIds.Add(stopId) : stopIds.Remove(stopId);
}
