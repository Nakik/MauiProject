using CashTrackerMaui.Pages;
using CashTrackerMaui.Services;
using Microsoft.Extensions.Logging;

namespace CashTrackerMaui;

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
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<ExpenseStore>();
        builder.Services.AddSingleton<AppSettingsService>();
        builder.Services.AddSingleton<FirebaseSettings>();
        builder.Services.AddSingleton<FirebaseSyncService>();
        builder.Services.AddSingleton<WeatherService>();

        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<AddExpensePage>();
        builder.Services.AddSingleton<ReportsPage>();
        builder.Services.AddSingleton<SettingsPage>();
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}
