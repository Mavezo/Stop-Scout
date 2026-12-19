using StopScout.Domain.Entities;

namespace StopScout.Application.Abstractions;

public interface IStopRepository
{
    /// <param name="forceRefresh">Ask the server even if a fresh local copy exists.</param>
    /// <exception cref="DataSourceException">No copy of the stops could be obtained.</exception>
    Task<IReadOnlyList<Stop>> GetAllAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);
}
