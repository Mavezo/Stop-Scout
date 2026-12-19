namespace StopScout.Infrastructure.Ztm.Dtos;

internal sealed record ZtmStopsDto(IReadOnlyList<ZtmStopDto>? Stops);

internal sealed record ZtmStopDto(
    int StopId,
    string? StopCode,
    string? StopName,
    string? ZoneName,
    string? Type,
    int? Virtual,
    int? Nonpassenger,
    double? StopLat,
    double? StopLon);
