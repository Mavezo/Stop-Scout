using StopScout.Application.Abstractions;
using StopScout.Application.UseCases;
using StopScout.Domain.Entities;
using StopScout.Domain.Formatting;

namespace StopScout.Tests.Application;

public sealed class GetLiveDeparturesUseCaseTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ExecuteAsync_OrdersByTimeAndDropsLongGoneDepartures()
    {
        var repository = new StubRepository(
            Departure("later", Now.AddMinutes(10)),
            Departure("exactly-two-minutes-ago", Now.AddMinutes(-2)),
            Departure("gone", Now.AddMinutes(-2).AddSeconds(-1)),
            Departure("no-time", null),
            Departure("soon", Now.AddMinutes(1)));
        var useCase = new GetLiveDeparturesUseCase(repository, new FrozenClock(Now));

        var departures = await useCase.ExecuteAsync(2072);

        Assert.Equal(["exactly-two-minutes-ago", "soon", "later"], departures.Select(departure => departure.Id));
        Assert.Equal(2072, repository.RequestedStopId);
    }

    private static Departure Departure(string id, DateTimeOffset? estimated) => new()
    {
        Id = id,
        RawRoute = "2",
        Line = "2",
        Headsign = "Oliwa",
        EstimatedTime = estimated,
        Delay = DelayFormatter.Format(0)
    };

    private sealed class StubRepository(params Departure[] departures) : IDepartureRepository
    {
        public int? RequestedStopId { get; private set; }

        public Task<IReadOnlyList<Departure>> GetByStopAsync(int stopId, CancellationToken cancellationToken = default)
        {
            RequestedStopId = stopId;
            return Task.FromResult<IReadOnlyList<Departure>>(departures);
        }
    }
}
