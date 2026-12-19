using StopScout.Maui.ViewModels;

namespace StopScout.Maui.Views;

public partial class DeparturesPage : ContentPage
{
    private readonly DeparturesViewModel _viewModel;
    private Window? _window;

    public DeparturesPage(DeparturesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Sending the app to the background does not raise OnDisappearing.
        // The page's own Window is still null here when the page is pushed.
        _window = Shell.Current.Window;
        _window.Stopped += OnWindowStopped;
        _window.Resumed += OnWindowResumed;

        await _viewModel.StartAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.Stop();

        if (_window is not null)
        {
            _window.Stopped -= OnWindowStopped;
            _window.Resumed -= OnWindowResumed;
            _window = null;
        }
    }

    private void OnWindowStopped(object? sender, EventArgs e) => _viewModel.Stop();

    private async void OnWindowResumed(object? sender, EventArgs e) => await _viewModel.StartAsync();
}
