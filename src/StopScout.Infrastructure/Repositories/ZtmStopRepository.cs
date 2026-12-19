using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Domain.ValueObjects;
using StopScout.Infrastructure.Ztm;
using StopScout.Infrastructure.Ztm.Dtos;

namespace StopScout.Infrastructure.Repositories;

public sealed class ZtmStopRepository : IStopRepository, IDisposable
{
    private readonly CachedZtmResource<ZtmStopsDto, IReadOnlyList<Stop>> _stops;

    public ZtmStopRepository(ZtmApiClient api, IClock clock, ZtmOptions options)
    {
        _stops = new(
            api,
            clock,
            options,
            ZtmEndpoints.Stops,
            "ztm-stops.json",
            ZtmJsonContext.Default.ZtmStopsDto,
            Map);
    }

    public Task<IReadOnlyList<Stop>> GetAllAsync(bool forceRefresh = false, CancellationToken cancellationToken = default) =>
        _stops.GetAsync(forceRefresh, cancellationToken);

    public void Dispose() => _stops.Dispose();

    private static List<Stop>? Map(ZtmStopsDto? response)
    {
        var stops = (response?.Stops ?? [])
            .Where(dto => !string.IsNullOrWhiteSpace(dto.StopName) && dto.Virtual is not 1 && dto.Nonpassenger is not 1)
            .Select(dto => new Stop
            {
                Id = dto.StopId,
                Name = dto.StopName!.Trim(),
                Zone = dto.ZoneName?.Trim() ?? string.Empty,
                PoleCode = dto.StopCode,
                Modes = MapModes(dto.Type),
                Latitude = dto.StopLat,
                Longitude = dto.StopLon
            })
            .ToList();

        return stops.Count == 0 ? null : stops;
    }

    private static TransportMode MapModes(string? type) => type switch
    {
        "BUS" => TransportMode.Bus,
        "TRAM" => TransportMode.Tram,
        "BUS_TRAM" => TransportMode.Bus | TransportMode.Tram,
        _ => TransportMode.None
    };
}
