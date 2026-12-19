using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;

namespace StopScout.Application.UseCases;

/// <summary>Resolves a pole id to the named stop it belongs to, with its sibling poles.</summary>
public sealed class FindStopGroupUseCase
{
    private readonly IStopRepository _stops;

    public FindStopGroupUseCase(IStopRepository stops)
    {
        _stops = stops;
    }

    public async Task<StopGroup?> ExecuteAsync(int stopId, CancellationToken cancellationToken = default)
    {
        var stops = await _stops.GetAllAsync(cancellationToken: cancellationToken);
        var target = stops.FirstOrDefault(stop => stop.Id == stopId);

        return target is null
            ? null
            : StopGroup.FromStops(stops.Where(stop => stop.Name == target.Name && stop.Zone == target.Zone)).Single();
    }
}
