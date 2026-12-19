using StopScout.Application;
using StopScout.Application.State;

namespace StopScout.Maui.Services;

/// <summary>Toggles favourites and tells the user when that is not possible.</summary>
public sealed class Favorites
{
    private readonly AppStore _store;

    public Favorites(AppStore store)
    {
        _store = store;
    }

    public async Task ToggleAsync(int stopId)
    {
        if (!_store.State.IsSignedIn)
        {
            await OfferSignInAsync();
            return;
        }

        try
        {
            await _store.ToggleFavoriteAsync(stopId);
        }
        catch (StorageException)
        {
            await Shell.Current.DisplayAlertAsync(
                "Nie zapisano zmiany",
                "Lista ulubionych wróciła do poprzedniego stanu. Spróbuj ponownie.",
                "OK");
        }
    }

    private static async Task OfferSignInAsync()
    {
        var accepted = await Shell.Current.DisplayAlertAsync(
            "Zaloguj się",
            "Ulubione przystanki są zapisywane na Twoim koncie.",
            "Przejdź do konta",
            "Nie teraz");

        if (accepted)
        {
            await Shell.Current.GoToAsync(AppRoutes.Account);
        }
    }
}
