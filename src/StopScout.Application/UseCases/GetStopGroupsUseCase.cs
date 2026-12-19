using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.UseCases;

public sealed class GetStopGroupsUseCase
{
    private readonly IStopRepository _stops;

    public GetStopGroupsUseCase(IStopRepository stops)
    {
        _stops = stops;
    }

    public async Task<IReadOnlyList<StopGroup>> ExecuteAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        var stops = await _stops.GetAllAsync(forceRefresh, cancellationToken);

        return StopGroup.FromStops(stops)
            .OrderBy(group => group.Name, PolishText.Order)
            .ThenBy(group => group.Zone, PolishText.Order)
            .ToList();
    }
}
