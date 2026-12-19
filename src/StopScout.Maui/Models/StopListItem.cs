using StopScout.Domain.Entities;
using StopScout.Domain.Formatting;
using StopScout.Domain.ValueObjects;

namespace StopScout.Maui.Models;

public sealed class StopListItem
{
    public StopListItem(StopGroup group, IReadOnlySet<int> favoriteStopIds)
    {
        var favorite = group.Poles.FirstOrDefault(pole => favoriteStopIds.Contains(pole.Id));
        IsFavorite = favorite is not null;
        StopId = (favorite ?? group.Poles[0]).Id;
        Name = group.Name;
        Modes = group.Modes;
        Details = string.Join(
            "  ·  ",
            new[] { group.Zone, PoleCountFormatter.Format(group.Poles.Count) }.Where(part => part.Length > 0));
        SearchKey = SearchText.Normalize(group.Name);
    }

    /// <summary>The pole to open first: the favourite one, if any.</summary>
    public int StopId { get; }

    public bool IsFavorite { get; }

    public string Name { get; }

    public string Details { get; }

    public string SearchKey { get; }

    public TransportMode Modes { get; }

    public bool HasTram => Modes.HasFlag(TransportMode.Tram);

    public bool HasBus => Modes.HasFlag(TransportMode.Bus);
}
