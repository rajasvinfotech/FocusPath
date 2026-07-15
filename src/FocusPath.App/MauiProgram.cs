using FocusPath.App.Application;
using FocusPath.App.Infrastructure;
using Microsoft.Extensions.Logging;
namespace FocusPath.App;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts => { });
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<MainPage>();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif
        builder.Services.AddSingleton<IClock, SystemClock>();
        builder.Services.AddSingleton<IFilePathProvider, MauiFilePathProvider>();
        builder.Services.AddSingleton<ILocalStorageService, JsonLocalStorageService>();
        builder.Services.AddSingleton<ILocalLogService, LocalLogService>();
        builder.Services.AddSingleton<AppRepository>();
        builder.Services.AddSingleton<AppState>();
        builder.Services.AddSingleton<AppInitializationService>();
        builder.Services.AddSingleton<GoalRules>();
        builder.Services.AddSingleton<TaskQualityService>();
        builder.Services.AddSingleton<ProgressService>();
        builder.Services.AddSingleton<RecommendationService>();
        builder.Services.AddSingleton<CommitmentService>();
        builder.Services.AddSingleton<FocusTimerService>();
        builder.Services.AddSingleton<BackupService>();
#if ANDROID
        builder.Services.AddSingleton<ILocalNotificationService, Platforms.Android.AndroidLocalNotificationService>();
#else
        builder.Services.AddSingleton<ILocalNotificationService, InAppNotificationService>();
#endif
        builder.Services.AddSingleton<CommitmentReminderScheduler>();
        return builder.Build();
    }
}
