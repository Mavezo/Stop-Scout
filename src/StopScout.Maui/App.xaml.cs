using StopScout.Application;
using StopScout.Application.State;

namespace StopScout.Maui;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly AppStore _store;

    public App(AppStore store)
    {
        InitializeComponent();
        _store = store;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        _ = RestoreSessionAsync();
        return new Window(new AppShell());
    }

    private async Task RestoreSessionAsync()
    {
        try
        {
            await _store.RestoreSessionAsync();
        }
        catch (StorageException)
        {
            // Departures work without an account; the login form reports the problem if it persists.
        }
    }
}
