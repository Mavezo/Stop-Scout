using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using StopScout.Application.Abstractions;
using StopScout.Infrastructure.Database;
using StopScout.Infrastructure.Repositories;
using StopScout.Infrastructure.Security;
using StopScout.Infrastructure.Stubs;
using StopScout.Infrastructure.Time;
using StopScout.Infrastructure.Ztm;

namespace StopScout.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddStopScoutInfrastructure(
        this IServiceCollection services,
        ZtmOptions ztmOptions,
        DatabaseOptions databaseOptions)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddZtm(ztmOptions);

        services.AddSingleton(databaseOptions);
        services.AddSingleton<StopScoutDatabase>();
        services.AddSingleton<IUserRepository, SqliteUserRepository>();
        services.AddSingleton<IFavoriteRepository, SqliteFavoriteRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ILocationService, NotImplementedLocationService>();

        return services;
    }

    private static void AddZtm(this IServiceCollection services, ZtmOptions options)
    {
        services.AddSingleton(options);
        services.AddTransient<CkanAuthorizationHandler>();
        services.AddSingleton<ZtmApiClient>();
        services.AddSingleton<IStopRepository, ZtmStopRepository>();
        services.AddSingleton<IVehicleRepository, ZtmVehicleRepository>();
        services.AddSingleton<IDepartureRepository, ZtmDepartureRepository>();

        services
            .AddHttpClient(ZtmApiClient.HttpClientName, client =>
            {
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
                client.DefaultRequestHeaders.UserAgent.ParseAdd("StopScout/1.0");

                // The resilience pipeline below owns the timeouts.
                client.Timeout = Timeout.InfiniteTimeSpan;
            })

            // The native Android handler reports DNS failures as WebException, which neither the retries nor
            // ZtmApiClient would recognise. The managed handler throws HttpRequestException on every platform.
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.All,
                ConnectTimeout = TimeSpan.FromSeconds(5)
            })
            .AddHttpMessageHandler<CkanAuthorizationHandler>()
            .AddResilienceHandler("ztm", pipeline => pipeline
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 2,
                    Delay = TimeSpan.FromMilliseconds(400),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true
                })
                .AddTimeout(TimeSpan.FromSeconds(10)));
    }
}
