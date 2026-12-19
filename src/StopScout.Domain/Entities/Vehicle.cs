namespace StopScout.Domain.Entities;

/// <summary>A tram or bus of the ZTM fleet.</summary>
public sealed class Vehicle
{
    /// <summary>Side number painted on the vehicle, matches <see cref="Departure.VehicleCode"/>.</summary>
    public required string Code { get; init; }

    public required string Model { get; init; }

    public int? ProductionYear { get; init; }

    /// <summary>Gdańsk names its newer trams after notable citizens.</summary>
    public string? Patron { get; init; }

    public bool HasAirConditioning { get; init; }

    public bool HasWheelchairRamp { get; init; }

    public bool HasBikeSpace { get; init; }

    public bool HasUsb { get; init; }
}
