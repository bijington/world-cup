using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using WorldCup.Api;
using WorldCup.Services;

namespace WorldCup;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddHttpClient<FootballDataService>();
        builder.Services.AddSingleton<CountryService>();
        builder.Services.AddSingleton<FootballDataService>();
        builder.Services.AddTransient<ViewModels.MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        // Load configuration using Shiny's platform bundle support
        // This loads appsettings.json from platform-specific locations:
        // - Android: Assets folder
        // - iOS/Mac: Bundle Resources
        // - Windows: Embedded resources
        // In DEBUG mode, also loads appsettings.Development.json for local API keys
#if DEBUG
        builder.Configuration.AddJsonPlatformBundle("Development");
#else
		builder.Configuration.AddJsonPlatformBundle();
#endif
        
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}