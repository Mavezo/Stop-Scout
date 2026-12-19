using StopScout.Maui.Models;
using StopScout.Maui.ViewModels;

namespace StopScout.Maui.Views;

public partial class StopsPage : ContentPage
{
    private const double HeroHeight = 288;
    private const double CompactHeroHeight = 148;

    private readonly StopsViewModel _viewModel;
    private bool _tramArrived;

    public StopsPage(StopsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);

        if (!_tramArrived)
        {
            _tramArrived = true;
            Tram.TranslationX = -180;
            _ = Tram.TranslateToAsync(0, 0, 1800, Easing.CubicOut);
        }
    }

    private void OnStopSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is StopListItem stop)
        {
            SearchEntry.Unfocus();
            StopList.SelectedItem = null;
            _viewModel.OpenStopCommand.Execute(stop);
        }
    }

    /// <summary>Gives the results the room of the illustration while the keyboard is up.</summary>
    private void OnSearchFocusChanged(object? sender, FocusEventArgs e)
    {
        var target = e.IsFocused ? CompactHeroHeight : HeroHeight;
        new Animation(height => Hero.HeightRequest = height, Hero.HeightRequest, target, Easing.CubicOut)
            .Commit(this, "HeroHeight", length: 220);
        _ = Skyline.FadeToAsync(e.IsFocused ? 0 : 1, 220);
        _ = Tram.FadeToAsync(e.IsFocused ? 0 : 1, 220);
    }
}
