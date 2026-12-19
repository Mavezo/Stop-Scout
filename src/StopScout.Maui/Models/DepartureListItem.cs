using System.Globalization;
using StopScout.Domain.Entities;
using StopScout.Domain.Formatting;
using StopScout.Domain.ValueObjects;

namespace StopScout.Maui.Models;

/// <summary>A record, so that an unchanged row compares equal and is not redrawn on refresh.</summary>
public sealed record DepartureListItem(
    string Line,
    LineKind LineKind,
    string Headsign,
    string Countdown,
    string TimeText,
    DelayStatus? Status,
    double Approach,
    string VehicleText,
    string Patron,
    bool HasAirConditioning,
    bool HasWheelchairRamp,
    bool HasBikeSpace,
    bool HasUsb)
{
    /// <summary>A vehicle enters the approach track this long before departure.</summary>
    private static readonly TimeSpan ApproachWindow = TimeSpan.FromMinutes(20);

    public bool IsLive => Status is not null;

    public bool HasPatron => Patron.Length > 0;

    public string Icon => LineKind == LineKind.Tram ? "ic_tram.png" : "ic_bus.png";

    /// <summary>Travelled part, the vehicle itself, remaining part, the stop.</summary>
    public ColumnDefinitionCollection ApproachColumns =>
    [
        new ColumnDefinition(new GridLength(Approach, GridUnitType.Star)),
        new ColumnDefinition(GridLength.Auto),
        new ColumnDefinition(new GridLength(1 - Approach, GridUnitType.Star)),
        new ColumnDefinition(GridLength.Auto)
    ];

    public string Description
    {
        get
        {
            string[] parts =
            [
                $"Linia {Line}", $"kierunek {Headsign}", Countdown, TimeText,
                Status?.DisplayText ?? "według rozkładu", VehicleText,
                HasAirConditioning ? "klimatyzacja" : string.Empty,
                HasWheelchairRamp ? "rampa dla wózków" : string.Empty,
                HasBikeSpace ? "miejsce na rower" : string.Empty,
                HasUsb ? "ładowarka USB" : string.Empty
            ];
            return string.Join(", ", parts.Where(part => part.Length > 0));
        }
    }

    public static DepartureListItem From(Departure departure, Vehicle? vehicle, DateTimeOffset now)
    {
        var time = departure.EffectiveTime!.Value;

        return new DepartureListItem(
            departure.Line,
            departure.LineKind,
            departure.Headsign,
            CountdownFormatter.Format(time, now),
            DescribeTime(time, departure.TheoreticalTime),
            departure.IsRealtime ? departure.Delay : null,
            Math.Clamp(1 - (time - now) / ApproachWindow, 0, 1),
            DescribeVehicle(departure.VehicleCode, vehicle),
            vehicle?.Patron ?? string.Empty,
            vehicle?.HasAirConditioning ?? false,
            vehicle?.HasWheelchairRamp ?? false,
            vehicle?.HasBikeSpace ?? false,
            vehicle?.HasUsb ?? false);
    }

    private static string DescribeTime(DateTimeOffset time, DateTimeOffset? planned)
    {
        var text = LocalTime(time);
        var plannedText = planned is null ? text : LocalTime(planned.Value);
        return text == plannedText ? $"Odjazd {text}" : $"Odjazd {text}  ·  plan {plannedText}";
    }

    private static string DescribeVehicle(string? code, Vehicle? vehicle)
    {
        if (code is null)
        {
            return "Brak danych o pojeździe";
        }

        if (vehicle is null)
        {
            return $"Pojazd nr {code}";
        }

        var year = vehicle.ProductionYear is { } built ? $"  ·  {built}" : string.Empty;
        return $"{vehicle.Model}{year}  ·  nr {code}";
    }

    private static string LocalTime(DateTimeOffset time) =>
        time.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
}
