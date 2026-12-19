using StopScout.Application.Abstractions;
using StopScout.Application.DependencyInjection;
using StopScout.Infrastructure.Database;
using StopScout.Infrastructure.DependencyInjection;
using StopScout.Infrastructure.Ztm;
using StopScout.Maui.Services;
using StopScout.Maui.ViewModels;
using StopScout.Maui.Views;
using Microsoft.Extensions.Logging;

namespace StopScout.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .ConfigureMauiHandlers(_ => RemoveEntryUnderline());

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddStopScoutApplication();
        builder.Services.AddStopScoutInfrastructure(
            new ZtmOptions { CacheDirectory = FileSystem.CacheDirectory },
            new DatabaseOptions { Path = Path.Combine(FileSystem.AppDataDirectory, "stopscout.db3") });
        builder.Services.AddSingleton<ISessionStorage, SecureSessionStorage>();
        builder.Services.AddSingleton<Favorites>();

        // View models of the tabs live as long as the store they listen to.
        builder.Services.AddSingleton<StopsViewModel>();
        builder.Services.AddTransient<StopsPage>();
        builder.Services.AddSingleton<AccountViewModel>();
        builder.Services.AddTransient<AccountPage>();
        builder.Services.AddTransient<DeparturesViewModel>();
        builder.Services.AddTransient<DeparturesPage>();

        return builder.Build();
    }

    /// <summary>Text fields sit in rounded containers, so the native Android underline is redundant.</summary>
    private static void RemoveEntryUnderline()
    {
#if ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, _) =>
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
#endif
    }
}
