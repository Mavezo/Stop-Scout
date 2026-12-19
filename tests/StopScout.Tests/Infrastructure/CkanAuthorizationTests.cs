namespace StopScout.Tests.Infrastructure;

public sealed class CkanAuthorizationTests
{
    private const string Stops = """{"stops":[{"stopId":1,"stopName":"Oliwa"}]}""";

    [Fact]
    public async Task Token_IsSentToCkanOnly()
    {
        using var server = new ZtmServer(token: "test-token").Returns(Stops).Returns(string.Empty);

        await server.Stops.GetAllAsync();
        await server.Departures.GetByStopAsync(1);

        Assert.Equal("test-token", server.Requests[0].Headers.GetValues("Authorization").Single());
        Assert.False(server.Requests[1].Headers.Contains("Authorization"));
    }

    [Fact]
    public async Task WithoutToken_RequestIsAnonymous()
    {
        using var server = new ZtmServer().Returns(Stops);

        await server.Stops.GetAllAsync();

        Assert.False(server.Requests[0].Headers.Contains("Authorization"));
    }
}
