using StopScout.Application.Abstractions;
using StopScout.Domain.Entities;
using StopScout.Domain.Rules;

namespace StopScout.Application.UseCases;

public sealed class GetLiveDeparturesUseCase
{
    private readonly IDepartureRepository _departures;
    private readonly IClock _clock;

    public GetLiveDeparturesUseCase(IDepartureRepository departures, IClock clock)
    {
        _departures = departures;
        _clock = clock;
    }

    public async Task<IReadOnlyList<Departure>> ExecuteAsync(int stopId, CancellationToken cancellationToken = default)
    {
        var departures = await _departures.GetByStopAsync(stopId, cancellationToken);
        var now = _clock.UtcNow;

        return departures
            .Where(departure => DepartureVisibilityRule.IsVisible(departure.EffectiveTime, now))
            .OrderBy(departure => departure.EffectiveTime)
            .ToList();
    }
}
