using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StopScout.Application;
using StopScout.Application.State;
using StopScout.Application.UseCases;
using StopScout.Domain.Entities;
using StopScout.Maui.Models;
using StopScout.Maui.Services;

namespace StopScout.Maui.ViewModels;

/// <summary>Login and registration form, or the profile with favourites once signed in.</summary>
public sealed partial class AccountViewModel : ObservableObject
{
    private readonly AppStore _store;
    private readonly LoginUserUseCase _login;
    private readonly RegisterUserUseCase _register;
    private readonly GetFavoriteStopsUseCase _getFavoriteStops;
    private readonly Favorites _favorites;
    private readonly ChipItem _loginMode = new("Logowanie", 0) { IsSelected = true };
    private readonly ChipItem _registerMode = new("Rejestracja", 1);

    public AccountViewModel(
        AppStore store,
        LoginUserUseCase login,
        RegisterUserUseCase register,
        GetFavoriteStopsUseCase getFavoriteStops,
        Favorites favorites)
    {
        _store = store;
        _login = login;
        _register = register;
        _getFavoriteStops = getFavoriteStops;
        _favorites = favorites;
        Modes = new[] { _loginMode, _registerMode };

        _store.Changed += async (_, _) => await ShowStateAsync();
        _ = ShowStateAsync();
    }

    public IReadOnlyList<ChipItem> Modes { get; }

    public bool IsSignedIn => _store.State.IsSignedIn;

    public bool IsSignedOut => !IsSignedIn;

    public string SignedInAs => _store.State.Account?.Username ?? string.Empty;

    public string Initial => SignedInAs.Length > 0 ? SignedInAs[..1].ToUpperInvariant() : string.Empty;

    public bool IsRegistering => _registerMode.IsSelected;

    public string SubmitText => IsRegistering ? "Utwórz konto" : "Zaloguj się";

    [ObservableProperty]
    public partial string Username { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string RepeatedPassword { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    public partial string FormError { get; private set; } = string.Empty;

    public bool HasFormError => FormError.Length > 0;

    [ObservableProperty]
    public partial bool IsSubmitting { get; private set; }

    [ObservableProperty]
    public partial IReadOnlyList<FavoriteListItem> FavoriteStops { get; private set; } = [];

    [RelayCommand]
    private void SelectMode(ChipItem selected)
    {
        foreach (var mode in Modes)
        {
            mode.IsSelected = mode == selected;
        }

        FormError = string.Empty;
        OnPropertyChanged(nameof(IsRegistering));
        OnPropertyChanged(nameof(SubmitText));
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        FormError = string.Empty;
        if (IsRegistering && Password != RepeatedPassword)
        {
            FormError = AccountErrorText.PasswordsDiffer;
            return;
        }

        IsSubmitting = true;
        try
        {
            await _store.SignInAsync(await AuthenticateAsync());
            Username = Password = RepeatedPassword = string.Empty;
            SelectMode(_loginMode);
        }
        catch (AccountException ex)
        {
            FormError = AccountErrorText.For(ex.Error);
        }
        catch (StorageException)
        {
            FormError = AccountErrorText.StorageFailed;
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    [RelayCommand]
    private void SignOut() => _store.SignOut();

    [RelayCommand]
    private static Task OpenFavoriteAsync(FavoriteListItem favorite) =>
        Shell.Current.GoToAsync(AppRoutes.DeparturesFor(favorite.StopId));

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task RemoveFavoriteAsync(FavoriteListItem favorite) => _favorites.ToggleAsync(favorite.StopId);

    private Task<User> AuthenticateAsync() => IsRegistering
        ? _register.ExecuteAsync(Username, Password)
        : _login.ExecuteAsync(Username, Password);

    private async Task ShowStateAsync()
    {
        OnPropertyChanged(nameof(IsSignedIn));
        OnPropertyChanged(nameof(IsSignedOut));
        OnPropertyChanged(nameof(SignedInAs));
        OnPropertyChanged(nameof(Initial));

        var stopIds = _store.State.FavoriteStopIds;
        var favorites = await DescribeFavoritesAsync(stopIds);

        // If the state moved on meanwhile, the newer call shows it.
        if (stopIds == _store.State.FavoriteStopIds)
        {
            FavoriteStops = favorites;
        }
    }

    private async Task<IReadOnlyList<FavoriteListItem>> DescribeFavoritesAsync(IReadOnlySet<int> stopIds)
    {
        try
        {
            var stops = await _getFavoriteStops.ExecuteAsync(stopIds);
            return stops.Select(FavoriteListItem.From).ToList();
        }
        catch (DataSourceException)
        {
            // Without the stop list the names are unknown, but the poles can still be opened.
            return stopIds.Order().Select(id => new FavoriteListItem(id, $"Przystanek {id}", "Brak nazwy offline")).ToList();
        }
    }
}
