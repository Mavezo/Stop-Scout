using System.Globalization;
using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Domain.Formatting;
using StopScout.Domain.Rules;
using StopScout.Infrastructure.Ztm;
using StopScout.Infrastructure.Ztm.Dtos;

namespace StopScout.Infrastructure.Repositories;

public sealed class ZtmDepartureRepository : IDepartureRepository
{
    private const string RealtimeStatus = "REALTIME";

    private readonly ZtmApiClient _api;

    public ZtmDepartureRepository(ZtmApiClient api)
    {
        _api = api;
    }

    public async Task<IReadOnlyList<Departure>> GetByStopAsync(int stopId, CancellationToken cancellationToken = default)
    {
        // A stop without upcoming departures comes back as an empty body.
        var response = await _api.GetAsync(
            ZtmEndpoints.Departures(stopId),
            ZtmJsonContext.Default.ZtmDeparturesDto,
            cancellationToken);

        return response?.Departures?.Select(Map).ToList() ?? [];
    }

    private static Departure Map(ZtmDepartureDto dto)
    {
        var line = RouteFormatter.Format(dto.RouteShortName);
        return new Departure
        {
            Id = dto.Id ?? string.Empty,
            RouteId = dto.RouteId,
            RawRoute = dto.RouteShortName ?? string.Empty,
            Line = line,
            LineKind = LineClassifier.Classify(line),
            Headsign = string.IsNullOrWhiteSpace(dto.Headsign) ? RouteFormatter.Fallback : dto.Headsign.Trim(),
            TheoreticalTime = dto.TheoreticalTime,
            EstimatedTime = dto.EstimatedTime,
            DelayInSeconds = dto.DelayInSeconds,
            VehicleCode = dto.VehicleCode?.ToString(CultureInfo.InvariantCulture),
            Delay = DelayFormatter.Format(dto.DelayInSeconds),
            IsRealtime = string.Equals(dto.Status, RealtimeStatus, StringComparison.OrdinalIgnoreCase)
        };
    }
}
