using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Maps;
using LocationHeatmap.Services;

namespace LocationHeatmap;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ✅ Register LocationDatabase
        // register the database without blocking the UI thread
        builder.Services.AddSingleton<LocationDatabase>(sp =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
            var db = new LocationDatabase(dbPath);
            // Note: initialization is deferred to avoid a long synchronous
            // call during app startup which can trigger a launch-timeout.
            // We'll initialize the database asynchronously when the UI is ready.
            return db;
        });

        // register pages so they can be resolved via DI; initialization
        // of the database itself happens later in MainPage.
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}