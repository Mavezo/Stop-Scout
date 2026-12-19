namespace StopScout.Domain.Entities;

/// <summary>A pole saved by a user, so a favourite also remembers the direction of travel.</summary>
public sealed class FavoriteStop
{
    public required string UserId { get; init; }

    public required int StopId { get; init; }
}
