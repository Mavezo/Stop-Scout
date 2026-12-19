using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.UseCases;

/// <summary>Resolves favourite ids to stops, ordered by name.</summary>
public sealed class GetFavoriteStopsUseCase
{
    private readonly IStopRepository _stops;

    public GetFavoriteStopsUseCase(IStopRepository stops)
    {
        _stops = stops;
    }

    public async Task<IReadOnlyList<Stop>> ExecuteAsync(
        IReadOnlySet<int> stopIds,
        CancellationToken cancellationToken = default)
    {
        if (stopIds.Count == 0)
        {
            return [];
        }

        var stops = await _stops.GetAllAsync(cancellationToken: cancellationToken);
        return stops
            .Where(stop => stopIds.Contains(stop.Id))
            .OrderBy(stop => stop.Name, PolishText.Order)
            .ThenBy(stop => stop.PoleCode, StringComparer.Ordinal)
            .ToList();
    }
}
