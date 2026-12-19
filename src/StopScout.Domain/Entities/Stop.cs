using StopScout.Domain.ValueObjects;

namespace StopScout.Domain.Entities;

/// <summary>A single pole where vehicles halt. Poles sharing a name form a <see cref="StopGroup"/>.</summary>
public sealed class Stop
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public string Zone { get; init; } = string.Empty;

    public string? PoleCode { get; init; }

    public TransportMode Modes { get; init; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }
}
