using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StopScout.Application;
using StopScout.Application.State;
using StopScout.Application.UseCases;
using StopScout.Domain.Entities;
using StopScout.Domain.Formatting;
using StopScout.Domain.ValueObjects;
using StopScout.Maui.Models;

namespace StopScout.Maui.ViewModels;

public sealed partial class StopsViewModel : LoadableViewModel
{
    private readonly GetStopGroupsUseCase _getStopGroups;
    private readonly AppStore _store;
    private IReadOnlyList<StopGroup> _groups = [];
    private IReadOnlyList<StopListItem> _all = [];

    public StopsViewModel(GetStopGroupsUseCase getStopGroups, AppStore store)
    {
        _getStopGroups = getStopGroups;
        _store = store;
        _store.Changed += (_, _) => ApplyFavorites();
        Filters = new[]
        {
            new ChipItem("Wszystkie", (int)TransportMode.None) { IsSelected = true },
            new ChipItem("Tramwaje", (int)TransportMode.Tram),
            new ChipItem("Autobusy", (int)TransportMode.Bus)
        };
    }

    public IReadOnlyList<ChipItem> Filters { get; }

    [ObservableProperty]
    public partial IReadOnlyList<StopListItem> Stops { get; private set; } = [];

    [ObservableProperty]
    public partial string Query { get; set; } = string.Empty;

    [RelayCommand]
    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        if (HasContent)
        {
            return;
        }

        ShowLoading();
        await FetchAsync(forceRefresh: false, cancellationToken);
    }

    [RelayCommand]
    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            await FetchAsync(forceRefresh: true, cancellationToken);
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private void SelectFilter(ChipItem selected)
    {
        foreach (var filter in Filters)
        {
            filter.IsSelected = filter == selected;
        }

        ApplyFilters();
    }

    [RelayCommand]
    private static Task OpenStopAsync(StopListItem stop) =>
        Shell.Current.GoToAsync(AppRoutes.DeparturesFor(stop.StopId));

    partial void OnQueryChanged(string value) => ApplyFilters();

    private async Task FetchAsync(bool forceRefresh, CancellationToken cancellationToken)
    {
        try
        {
            _groups = await _getStopGroups.ExecuteAsync(forceRefresh, cancellationToken);
            ApplyFavorites();
            ShowContent();
        }
        catch (DataSourceException ex)
        {
            ShowError(ex.Error, "Pokazujemy zapisaną listę.");
        }
    }

    private void ApplyFavorites()
    {
        _all = _groups.Select(group => new StopListItem(group, _store.State.FavoriteStopIds)).ToList();
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var query = SearchText.Normalize(Query);
        var mode = (TransportMode)Filters.Single(filter => filter.IsSelected).Value;

        Stops = _all
            .Where(stop => stop.Modes.HasFlag(mode) && stop.SearchKey.Contains(query, StringComparison.Ordinal))
            .OrderByDescending(stop => stop.IsFavorite)
            .ThenByDescending(stop => stop.SearchKey.StartsWith(query, StringComparison.Ordinal))
            .ToList();
    }
}
