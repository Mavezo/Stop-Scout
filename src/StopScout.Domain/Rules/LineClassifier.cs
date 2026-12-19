using System.Globalization;
using StopScout.Domain.ValueObjects;

namespace StopScout.Domain.Rules;

/// <summary>Derives the kind of a line from its public number, which the departures feed does not state.</summary>
public static class LineClassifier
{
    // Gdańsk keeps one- and two-digit numbers below 20 for trams; Gdynia trolleybuses start at 20.
    private const int FirstNonTramNumber = 20;

    public static LineKind Classify(string line)
    {
        if (line.Length > 1 && line[0] == 'N' && char.IsAsciiDigit(line[1]))
        {
            return LineKind.Night;
        }

        return int.TryParse(line, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number is > 0 and < FirstNonTramNumber
                ? LineKind.Tram
                : LineKind.Bus;
    }
}
