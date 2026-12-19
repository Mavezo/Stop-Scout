using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using StopScout.Application.Abstractions;
using StopScout.Infrastructure.Database;
using StopScout.Infrastructure.DependencyInjection;
using StopScout.Infrastructure.Ztm;

namespace StopScout.Tests.Infrastructure;

/// <summary>The production HTTP pipeline with only the network replaced.</summary>
internal sealed class ZtmServer : IDisposable
{
    private readonly NetworkStub _network = new();
    private readonly ServiceProvider _services;

    public ZtmServer(IClock? clock = null, string? cacheDirectory = null, string? token = null)
    {
        var services = new ServiceCollection();
        services.AddStopScoutInfrastructure(new ZtmOptions
        {
            CacheDirectory = cacheDirectory ?? Path.Combine(Path.GetTempPath(), "stopscout-tests", Guid.NewGuid().ToString("N")),
            CkanApiToken = token
        }, new DatabaseOptions { Path = ":memory:" });
        services.AddHttpClient(ZtmApiClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => _network);
        if (clock is not null)
        {
            services.AddSingleton(clock);
        }

        _services = services.BuildServiceProvider();
    }

    public IStopRepository Stops => _services.GetRequiredService<IStopRepository>();

    public IDepartureRepository Departures => _services.GetRequiredService<IDepartureRepository>();

    public IVehicleRepository Vehicles => _services.GetRequiredService<IVehicleRepository>();

    public List<HttpRequestMessage> Requests => _network.Requests;

    public ZtmServer Returns(string body, HttpStatusCode status = HttpStatusCode.OK)
    {
        _network.Responses.Enqueue(() => new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        });
        return this;
    }

    public ZtmServer Fails(Exception exception, int times = 1)
    {
        for (var i = 0; i < times; i++)
        {
            _network.Responses.Enqueue(() => throw exception);
        }

        return this;
    }

    public void Dispose() => _services.Dispose();

    private sealed class NetworkStub : HttpMessageHandler
    {
        public Queue<Func<HttpResponseMessage>> Responses { get; } = [];

        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Requests.Add(request);
            return Task.FromResult(Responses.Dequeue()());
        }
    }
}
