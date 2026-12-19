using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Infrastructure.Ztm;
using StopScout.Infrastructure.Ztm.Dtos;

namespace StopScout.Infrastructure.Repositories;

public sealed class ZtmVehicleRepository : IVehicleRepository, IDisposable
{
    private const string NoPatron = "brak";

    private readonly CachedZtmResource<ZtmVehiclesDto, IReadOnlyDictionary<string, Vehicle>> _fleet;

    public ZtmVehicleRepository(ZtmApiClient api, IClock clock, ZtmOptions options)
    {
        _fleet = new(
            api,
            clock,
            options,
            ZtmEndpoints.Vehicles,
            "ztm-vehicles.json",
            ZtmJsonContext.Default.ZtmVehiclesDto,
            Map);
    }

    public Task<IReadOnlyDictionary<string, Vehicle>> GetFleetAsync(CancellationToken cancellationToken = default) =>
        _fleet.GetAsync(forceRefresh: false, cancellationToken);

    public void Dispose() => _fleet.Dispose();

    private static Dictionary<string, Vehicle>? Map(ZtmVehiclesDto? response)
    {
        var fleet = new Dictionary<string, Vehicle>();
        foreach (var dto in response?.Results ?? [])
        {
            if (!string.IsNullOrWhiteSpace(dto.VehicleCode))
            {
                fleet[dto.VehicleCode] = Map(dto, dto.VehicleCode);
            }
        }

        return fleet.Count == 0 ? null : fleet;
    }

    private static Vehicle Map(ZtmVehicleDto dto, string code) => new()
    {
        Code = code,
        Model = $"{ShortBrand(dto.Brand)} {dto.Model}".Trim(),
        ProductionYear = dto.ProductionYear,
        Patron = string.IsNullOrWhiteSpace(dto.Patron) || dto.Patron == NoPatron ? null : dto.Patron.Trim(),
        HasAirConditioning = dto.AirConditioning is true,
        HasWheelchairRamp = dto.WheelchairsRamp is true,
        HasBikeSpace = dto.BikeHolders > 0,
        HasUsb = dto.Usb is true
    };

    /// <summary>The register mixes everyday brands with full company names.</summary>
    private static string ShortBrand(string? brand) => brand?.Trim() switch
    {
        null => string.Empty,
        var name when name.StartsWith("Pesa", StringComparison.Ordinal) => "Pesa",
        var name when name.StartsWith("Waggonfabrik", StringComparison.Ordinal) => "Düwag",
        var name => name
    };
}
