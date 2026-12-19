using StopScout.Domain.Entities;

namespace StopScout.Application.Abstractions;

public interface IVehicleRepository
{
    /// <returns>Vehicles by their side number.</returns>
    /// <exception cref="DataSourceException">No copy of the fleet could be obtained.</exception>
    Task<IReadOnlyDictionary<string, Vehicle>> GetFleetAsync(CancellationToken cancellationToken = default);
}
