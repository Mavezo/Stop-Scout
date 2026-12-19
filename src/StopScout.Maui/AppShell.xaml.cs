using StopScout.Maui.Views;

namespace StopScout.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(AppRoutes.Departures, typeof(DeparturesPage));
    }
}
