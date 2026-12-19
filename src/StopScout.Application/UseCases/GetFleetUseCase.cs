using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.UseCases;

/// <summary>Vehicle details only enrich departures, so a failure yields an empty fleet instead of an error.</summary>
public sealed class GetFleetUseCase
{
    private readonly IVehicleRepository _vehicles;

    public GetFleetUseCase(IVehicleRepository vehicles)
    {
        _vehicles = vehicles;
    }

    public async Task<IReadOnlyDictionary<string, Vehicle>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _vehicles.GetFleetAsync(cancellationToken);
        }
        catch (DataSourceException)
        {
            return new Dictionary<string, Vehicle>();
        }
    }
}
