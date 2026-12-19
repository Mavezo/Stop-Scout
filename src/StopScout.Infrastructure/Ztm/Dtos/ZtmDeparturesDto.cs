namespace StopScout.Infrastructure.Ztm.Dtos;

internal sealed record ZtmDeparturesDto(DateTimeOffset? LastUpdate, IReadOnlyList<ZtmDepartureDto>? Departures);

internal sealed record ZtmDepartureDto(
    string? Id,
    int? DelayInSeconds,
    DateTimeOffset? EstimatedTime,
    DateTimeOffset? TheoreticalTime,
    string? Headsign,
    int? RouteId,
    string? RouteShortName,
    string? Status,
    int? VehicleCode);
