using StopScout.Application;
using StopScout.Domain.ValueObjects;

namespace StopScout.Tests.Infrastructure;

public sealed class ZtmStopRepositoryTests : IDisposable
{
    private const string Response =
        """
        {"lastUpdate":"2026-12-18 02:28:55","stops":[
        {"stopId":2072,"stopCode":"02","stopName":"Wyspiańskiego","zoneName":"Gdańsk","virtual":0,"nonpassenger":0,"stopLat":54.37641,"stopLon":18.62351,"type":"TRAM","parentStation":null},
        {"stopId":7,"stopCode":"01","stopName":"Wirtualny","zoneName":"Gdańsk","virtual":1,"nonpassenger":0,"stopLat":54.1,"stopLon":18.1,"type":"BUS"},
        {"stopId":8,"stopCode":null,"stopName":null,"zoneName":null,"virtual":null,"nonpassenger":null,"stopLat":54.1,"stopLon":18.1,"type":"UNKNOWN"}]}
        """;

    private readonly string _cacheDirectory = Path.Combine(Path.GetTempPath(), "stopscout-tests", Guid.NewGuid().ToString("N"));
    private readonly FrozenClock _clock = new(new DateTimeOffset(2026, 12, 18, 20, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task GetAll_MapsPassengerStopsOnly()
    {
        using var server = Server().Returns(Response);

        var stop = Assert.Single(await server.Stops.GetAllAsync());

        Assert.Equal(2072, stop.Id);
        Assert.Equal("Wyspiańskiego", stop.Name);
        Assert.Equal("02", stop.PoleCode);
        Assert.Equal(TransportMode.Tram, stop.Modes);
        Assert.Equal(54.37641, stop.Latitude);
    }

    [Fact]
    public async Task GetAll_FreshCopy_IsServedFromMemoryAndDisk()
    {
        using (var server = Server().Returns(Response))
        {
            await server.Stops.GetAllAsync();
            await server.Stops.GetAllAsync();
            Assert.Single(server.Requests);
        }

        _clock.UtcNow += TimeSpan.FromHours(23);
        using var restarted = Server();

        Assert.Single(await restarted.Stops.GetAllAsync());
        Assert.Empty(restarted.Requests);
    }

    [Fact]
    public async Task GetAll_OutdatedCopy_IsDownloadedAgain()
    {
        using var server = Server().Returns(Response).Returns(Response);
        await server.Stops.GetAllAsync();

        _clock.UtcNow += TimeSpan.FromHours(25);
        await server.Stops.GetAllAsync();

        Assert.Equal(2, server.Requests.Count);
    }

    [Fact]
    public async Task GetAll_OfflineWithOutdatedCopy_ReturnsTheCopy()
    {
        using var server = Server().Returns(Response).Fails(new HttpRequestException(), times: 3);
        await server.Stops.GetAllAsync();

        _clock.UtcNow += TimeSpan.FromDays(3);

        Assert.Single(await server.Stops.GetAllAsync());
    }

    [Fact]
    public async Task GetAll_ForcedRefreshOffline_ReportsTheProblem()
    {
        using var server = Server().Returns(Response).Fails(new HttpRequestException(), times: 3);
        await server.Stops.GetAllAsync();

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Stops.GetAllAsync(forceRefresh: true));

        Assert.Equal(DataSourceError.Offline, exception.Error);
        Assert.Single(await server.Stops.GetAllAsync());
    }

    [Fact]
    public async Task GetAll_DamagedCacheFile_IsReplaced()
    {
        Directory.CreateDirectory(_cacheDirectory);
        await File.WriteAllTextAsync(Path.Combine(_cacheDirectory, "ztm-stops.json"), "{\"stops\":[{");
        using var server = Server().Returns(Response);

        Assert.Single(await server.Stops.GetAllAsync());
    }

    [Fact]
    public async Task GetAll_WithoutStops_IsInvalidResponse()
    {
        using var server = Server().Returns("""{"stops":[]}""");

        var exception = await Assert.ThrowsAsync<DataSourceException>(() => server.Stops.GetAllAsync());

        Assert.Equal(DataSourceError.InvalidResponse, exception.Error);
    }

    public void Dispose()
    {
        if (Directory.Exists(_cacheDirectory))
        {
            Directory.Delete(_cacheDirectory, recursive: true);
        }
    }

    private ZtmServer Server() => new(_clock, _cacheDirectory);
}
