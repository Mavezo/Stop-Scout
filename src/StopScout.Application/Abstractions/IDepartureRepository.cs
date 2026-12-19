using StopScout.Domain.Entities;

namespace StopScout.Application.Abstractions;

public interface IDepartureRepository
{
    /// <exception cref="DataSourceException">The departures could not be obtained.</exception>
    Task<IReadOnlyList<Departure>> GetByStopAsync(int stopId, CancellationToken cancellationToken = default);
}
