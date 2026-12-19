using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StopScout.Application;
using StopScout.Application.Abstractions;
using StopScout.Application.State;
using StopScout.Application.UseCases;
using StopScout.Domain.Entities;
using StopScout.Domain.Rules;
using StopScout.Maui.Models;
using StopScout.Maui.Services;

namespace StopScout.Maui.ViewModels;

/// <summary>Live departures of one stop. Polls ZTM between <see cref="StartAsync"/> and <see cref="Stop"/>.</summary>
public sealed partial class DeparturesViewModel : LoadableViewModel, IQueryAttributable
{
    // The API caches its answers for 20 seconds, asking more often returns the same data.
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(30);

    private readonly GetLiveDeparturesUseCase _getLiveDepartures;
    private readonly FindStopGroupUseCase _findStopGroup;
    private readonly GetFleetUseCase _getFleet;
    private readonly AppStore _store;
    private readonly Favorites _favorites;
    private readonly IClock _clock;

    private IReadOnlyList<Departure> _latest = [];
    private IReadOnlyDictionary<string, Vehicle> _fleet = new Dictionary<string, Vehicle>();
    private CancellationTokenSource? _visible;
    private int _stopId;

    public DeparturesViewModel(
        GetLiveDeparturesUseCase getLiveDepartures,
        FindStopGroupUseCase findStopGroup,
        GetFleetUseCase getFleet,
        AppStore store,
        Favorites favorites,
        IClock clock)
    {
        _getLiveDepartures = getLiveDepartures;
        _findStopGroup = findStopGroup;
        _getFleet = getFleet;
        _store = store;
        _favorites = favorites;
        _clock = clock;
    }

    public ObservableCollection<DepartureListItem> Departures { get; } = [];

    [ObservableProperty]
    public partial string StopName { get; private set; } = "Przystanek";

    [ObservableProperty]
    public partial string StopDetails { get; private set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasManyPoles))]
    public partial IReadOnlyList<ChipItem> Poles { get; private set; } = [];

    [ObservableProperty]
    public partial string UpdatedText { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsFavorite { get; private set; }

    public bool HasManyPoles => Poles.Count > 1;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(AppRoutes.StopIdParameter, out var value)
            && int.TryParse(value?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var stopId))
        {
            _stopId = stopId;
        }
    }

    public async Task StartAsync()
    {
        Stop();
        _visible = new CancellationTokenSource();
        var token = _visible.Token;

        // The store outlives this page, so it is followed only while the page is on screen.
        _store.Changed += OnStoreChanged;
        ShowFavorite();
        try
        {
            await DescribeStopAsync(token);

            using var timer = new PeriodicTimer(PollingInterval);
            do
            {
                await FetchAsync(token);
                await AddVehicleDetailsAsync(token);
            }
            while (await timer.WaitForNextTickAsync(token));
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // The page was left or another pole was chosen.
        }
    }

    public void Stop()
    {
        _store.Changed -= OnStoreChanged;
        _visible?.Cancel();
        _visible?.Dispose();
        _visible = null;
    }

    // Retrying and choosing a pole keep running while the stop is polled, so they must stay available meanwhile.
    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task RetryAsync()
    {
        ShowLoading();
        return StartAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            await FetchAsync(_visible?.Token ?? CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            // The page was left while refreshing.
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task SelectPoleAsync(ChipItem pole)
    {
        if (pole.IsSelected)
        {
            return Task.CompletedTask;
        }

        _stopId = pole.Value;
        _latest = [];
        Departures.Clear();
        return RetryAsync();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task ToggleFavoriteAsync() => _favorites.ToggleAsync(_stopId);

    [RelayCommand]
    private static Task GoBackAsync() => Shell.Current.GoToAsync("..");

    private void OnStoreChanged(object? sender, EventArgs e) => ShowFavorite();

    private void ShowFavorite() => IsFavorite = _store.State.FavoriteStopIds.Contains(_stopId);

    private async Task DescribeStopAsync(CancellationToken cancellationToken)
    {
        StopGroup? group;
        try
        {
            group = await _findStopGroup.ExecuteAsync(_stopId, cancellationToken);
        }
        catch (DataSourceException)
        {
            // Departures are still useful without the name of the stop.
            group = null;
        }

        if (group is null)
        {
            StopDetails = $"Nr {_stopId}";
            return;
        }

        var pole = group.Poles.First(stop => stop.Id == _stopId);
        StopName = group.Name;
        StopDetails = $"{group.Zone}  ·  słupek {pole.PoleCode}  ·  nr {pole.Id}";

        if (Poles.Count == 0)
        {
            Poles = group.Poles.Select(stop => new ChipItem(stop.PoleCode ?? $"{stop.Id}", stop.Id)).ToList();
        }

        foreach (var chip in Poles)
        {
            chip.IsSelected = chip.Value == _stopId;
        }
    }

    /// <summary>Runs after the departures are on screen, so a slow vehicle register never delays them.</summary>
    private async Task AddVehicleDetailsAsync(CancellationToken cancellationToken)
    {
        if (_fleet.Count > 0 || !HasContent)
        {
            return;
        }

        _fleet = await _getFleet.ExecuteAsync(cancellationToken);
        Render();
    }

    private async Task FetchAsync(CancellationToken cancellationToken)
    {
        try
        {
            _latest = await _getLiveDepartures.ExecuteAsync(_stopId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            Render();
            UpdatedText = _clock.UtcNow.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            ShowContent();
        }
        catch (DataSourceException ex)
        {
            // Old departures keep counting down, so the list stays truthful while offline.
            Render();
            ShowError(ex.Error, $"Dane z {UpdatedText}.");
        }
    }

    private Vehicle? FindVehicle(Departure departure) =>
        departure.VehicleCode is { } code ? _fleet.GetValueOrDefault(code) : null;

    private void Render()
    {
        var now = _clock.UtcNow;
        var rows = _latest
            .Where(departure => DepartureVisibilityRule.IsVisible(departure.EffectiveTime, now))
            .Select(departure => DepartureListItem.From(departure, FindVehicle(departure), now))
            .ToList();

        // Rows are patched in place: resetting the list would lose the scroll position on every poll.
        for (var i = 0; i < rows.Count; i++)
        {
            if (i == Departures.Count)
            {
                Departures.Add(rows[i]);
            }
            else if (Departures[i] != rows[i])
            {
                Departures[i] = rows[i];
            }
        }

        while (Departures.Count > rows.Count)
        {
            Departures.RemoveAt(Departures.Count - 1);
        }
    }
}
