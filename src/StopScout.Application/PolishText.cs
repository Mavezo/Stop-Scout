using System.Globalization;

namespace StopScout.Application;

internal static class PolishText
{
    public static readonly StringComparer Order =
        StringComparer.Create(CultureInfo.GetCultureInfo("pl-PL"), ignoreCase: true);
}
