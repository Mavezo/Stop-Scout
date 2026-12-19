using StopScout.Domain.Entities;

namespace StopScout.Maui.Models;

public sealed record FavoriteListItem(int StopId, string Name, string Details)
{
    public static FavoriteListItem From(Stop stop) =>
        new(stop.Id, stop.Name, $"{stop.Zone}  ·  słupek {stop.PoleCode}");
}
