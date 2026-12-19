using Microsoft.Extensions.DependencyInjection;
using StopScout.Application.State;
using StopScout.Application.UseCases;

namespace StopScout.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddStopScoutApplication(this IServiceCollection services)
    {
        services.AddTransient<GetLiveDeparturesUseCase>();
        services.AddTransient<GetFleetUseCase>();
        services.AddTransient<GetStopGroupsUseCase>();
        services.AddTransient<FindStopGroupUseCase>();
        services.AddTransient<GetFavoriteStopsUseCase>();
        services.AddTransient<RegisterUserUseCase>();
        services.AddTransient<LoginUserUseCase>();

        // One instance for the whole app: every screen must see the same session and favourites.
        services.AddSingleton<AppStore>();
        return services;
    }
}
