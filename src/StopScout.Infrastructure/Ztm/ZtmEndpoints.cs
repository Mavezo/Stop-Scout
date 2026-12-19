using System.Globalization;

namespace StopScout.Infrastructure.Ztm;

/// <summary>Open data of ZTM Gdańsk, dataset "tristar": https://ckan.multimediagdansk.pl/dataset/tristar</summary>
public static class ZtmEndpoints
{
    public const string CkanHost = "ckan.multimediagdansk.pl";

    /// <summary>Stops served by ZTM Gdańsk. The "stops.json" sibling repeats them for every day and weighs 11 MB.</summary>
    public static readonly Uri Stops = new(
        $"https://{CkanHost}/dataset/c24aa637-3619-4dc2-a171-a23eec8f2172/resource/d3e96eb6-25ad-4d6c-8651-b1eb39155945/download/stopsingdansk.json");

    /// <summary>Register of trams and buses with their equipment.</summary>
    public static readonly Uri Vehicles = new("https://files.cloudgdansk.pl/d/otwarte-dane/ztm/baza-pojazdow.json?v=2");

    public static Uri Departures(int stopId) =>
        new(string.Create(CultureInfo.InvariantCulture, $"https://ckan2.multimediagdansk.pl/departures?stopId={stopId}"));
}
