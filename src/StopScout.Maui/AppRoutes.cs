using System.Globalization;

namespace StopScout.Maui;

/// <summary>Pages pushed on top of the tabs, addressed like URLs.</summary>
public static class AppRoutes
{
    public const string Departures = "departures";

    /// <summary>The account tab; the leading slashes leave any pushed page.</summary>
    public const string Account = "//account";

    public const string StopIdParameter = "stopId";

    public static string DeparturesFor(int stopId) =>
        string.Create(CultureInfo.InvariantCulture, $"{Departures}?{StopIdParameter}={stopId}");
}
