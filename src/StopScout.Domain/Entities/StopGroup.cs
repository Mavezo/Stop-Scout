using StopScout.Domain.ValueObjects;

namespace StopScout.Domain.Entities;

/// <summary>All poles of one named stop, e.g. both directions of "Wyspiańskiego".</summary>
public sealed class StopGroup
{
    private StopGroup(string name, string zone, IReadOnlyList<Stop> poles)
    {
        Name = name;
        Zone = zone;
        Poles = poles;
        Modes = poles.Aggregate(TransportMode.None, (modes, pole) => modes | pole.Modes);
    }

    public string Name { get; }

    public string Zone { get; }

    public IReadOnlyList<Stop> Poles { get; }

    public TransportMode Modes { get; }

    public static IReadOnlyList<StopGroup> FromStops(IEnumerable<Stop> stops)
    {
        // Neighbouring towns reuse names such as "Dworcowa", so the zone is part of the identity.
        return stops
            .GroupBy(stop => (stop.Name, stop.Zone))
            .Select(group => new StopGroup(
                group.Key.Name,
                group.Key.Zone,
                group.OrderBy(stop => stop.PoleCode, StringComparer.Ordinal).ThenBy(stop => stop.Id).ToList()))
            .ToList();
    }
}
