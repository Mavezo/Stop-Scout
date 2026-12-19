using System.Net;
using StopScout.Application;
using StopScout.Domain.ValueObjects;

namespace StopScout.Tests.Infrastructure;

public sealed class ZtmDepartureRepositoryTests
{
    // Recorded from ckan2.multimediagdansk.pl, shortened to two departures.
    private const string Response =
        """
        {"lastUpdate":"2026-12-18T20:43:11Z","departures":[
        {"id":"T201R8","delayInSeconds":155,"estimatedTime":"2026-12-18T20:46:24Z","headsign":"Głęboka","routeId":8,"routeShortName":"8","scheduledTripStartTime":"2026-12-18T20:24:00Z","tripId":201,"status":"REALTIME","theoreticalTime":"2026-12-18T20:49:00Z","timestamp":"2026-12-18T20:43:09Z","trip":31796464,"vehicleCode":1082,"vehicleId":145831,"vehicleService":"008-01"},
        {"id":"T11R110","delayInSeconds":null,"estimatedTime":"2026-12-18T21:00:00Z","headsign":"Port Lotniczy","routeId":110,"routeShortName":"110","scheduledTripStartTime":"2026-12-18T20:30:00Z","tripId":11,"status":"SCHEDULED","theoreticalTime":"2026-12-18T21:00:00Z","timestamp":"2026-12-18T20:44:17Z","trip":31799516,"vehicleCode":null,"vehicleId":null,"vehicleService":"110-01"}]}
        """;

    [Fact]
    public async Task GetByStop_MapsLiveAndScheduledDepartures()
    {
        using var server = new ZtmServer().Returns(Response);

        var departures = await server.Departures.GetByStopAsync(2072);

        Assert.Equal("https://ckan2.multimediagdansk.pl/departures?stopId=2072", server.Requests.Single().RequestUri!.ToString());
        Assert.Equal(2, departures.Count);

        var live = departures[0];
        Assert.Equal("8", live.Line);
        Assert.Equal(LineKind.Tram, live.LineKind);
        Assert.Equal("Głęboka", live.Headsign);
        Assert.Equal(new DateTimeOffset(2026, 12, 18, 20, 46, 24, TimeSpan.Zero), live.EffectiveTime);
        Assert.Equal("+2 min", live.Delay.DisplayText);
        Assert.Equal("1082", live.VehicleCode);
        Assert.True(live.IsRealtime);

        Assert.Null(departures[1].VehicleCode);
        Assert.False(departures[1].IsRealtime);
    }

    [Fact]
    public async Task GetByStop_EmptyBody_MeansNoDepartures()
    {
        using var server = new ZtmServer().Returns(string.Empty);

        Assert.Empty(await server.Departures.GetByStopAsync(99999));
    }

    [Fact]
    public async Task GetByStop_RetriesTransientFailure()
    {
        using var server = new ZtmServer()
            .Returns("{}", HttpStatusCode.ServiceUnavailable)
            .Returns(Response);

        Assert.Equal(2, (await server.Departures.GetByStopAsync(2072)).Count);
        Assert.Equal(2, server.Requests.Count);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, DataSourceError.ServerError)]
    [InlineData(HttpStatusCode.Unauthorized, DataSourceError.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden, DataSourceError.Unauthorized)]
    public async Task GetByStop_ClientError_IsReportedWithoutRetry(HttpStatusCode status, DataSourceError expected)
    {
        using var server = new ZtmServer().Returns("{}", status);

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Departures.GetByStopAsync(1));

        Assert.Equal(expected, exception.Error);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task GetByStop_NoConnection_IsOffline()
    {
        using var server = new ZtmServer().Fails(new HttpRequestException("No such host"), times: 3);

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Departures.GetByStopAsync(1));

        Assert.Equal(DataSourceError.Offline, exception.Error);
    }

    [Fact]
    public async Task GetByStop_TransportTimeout_IsTimeout()
    {
        using var server = new ZtmServer().Fails(new TaskCanceledException("Socket timeout"));

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Departures.GetByStopAsync(1));

        Assert.Equal(DataSourceError.Timeout, exception.Error);
    }

    [Fact]
    public async Task GetByStop_HtmlInsteadOfJson_IsInvalidResponse()
    {
        using var server = new ZtmServer().Returns("<!DOCTYPE html>");

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Departures.GetByStopAsync(1));

        Assert.Equal(DataSourceError.InvalidResponse, exception.Error);
    }

    [Fact]
    public async Task GetByStop_CancelledByCaller_StaysCancellation()
    {
        using var server = new ZtmServer();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => server.Departures.GetByStopAsync(1, cancellation.Token));
    }
}
