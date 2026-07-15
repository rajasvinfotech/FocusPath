#if ANDROID
using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using FocusPath.App.Domain;
using FocusPath.App.Infrastructure;

namespace FocusPath.App.Platforms.Android;

public sealed class AndroidLocalNotificationService : ILocalNotificationService
{
    private const string CommitmentChannel = "focuspath.commitments";
    private const string DailyPlanningChannel = "focuspath.daily";
    private const string HabitsChannel = "focuspath.habits";
    private const string ReviewsChannel = "focuspath.reviews";
    private const string SystemChannel = "focuspath.system";

    private const int PermissionRequestCode = 4210;

    private readonly Context _context =
        global::Android.App.Application.Context;

    public event EventHandler<LocalNotificationEventArgs>? NotificationReceived;

    public AndroidLocalNotificationService()
    {
        CreateChannels();
    }

    public async Task<bool> RequestPermissionAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (Build.VERSION.SdkInt < BuildVersionCodes.Tiramisu)
        {
            return true;
        }

        var activity = Platform.CurrentActivity;
        if (activity is null)
        {
            return false;
        }

        var currentPermission = activity.CheckSelfPermission(
            Manifest.Permission.PostNotifications);

        if (currentPermission == Permission.Granted)
        {
            return true;
        }

        activity.RequestPermissions(
            [Manifest.Permission.PostNotifications],
            PermissionRequestCode);

        // Android reports the final result through the Activity permission callback.
        // This small delay only allows the immediate permission state to settle.
        await Task.Delay(
            TimeSpan.FromMilliseconds(300),
            cancellationToken);

        return activity.CheckSelfPermission(
            Manifest.Permission.PostNotifications) == Permission.Granted;
    }

    public Task<NotificationPermissionState> GetPermissionStateAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (Build.VERSION.SdkInt < BuildVersionCodes.Tiramisu)
        {
            return Task.FromResult(
                NotificationPermissionState.NotRequired);
        }

        var permission = _context.CheckSelfPermission(
            Manifest.Permission.PostNotifications);

        var state = permission == Permission.Granted
            ? NotificationPermissionState.Granted
            : NotificationPermissionState.Denied;

        return Task.FromResult(state);
    }

    public Task<int> ScheduleAsync(
        LocalNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var receiverIntent = new Intent(
            _context,
            typeof(NotificationReceiver));

        receiverIntent.PutExtra("id", request.Id);
        receiverIntent.PutExtra("title", request.Title);
        receiverIntent.PutExtra("message", request.Message);
        receiverIntent.PutExtra("route", request.Route ?? "/today");
        receiverIntent.PutExtra("notificationType", request.Type.ToString());
        receiverIntent.PutExtra("groupKey", request.GroupKey);

        var pendingIntent = PendingIntent.GetBroadcast(
            _context,
            request.Id,
            receiverIntent,
            PendingIntentFlags.UpdateCurrent |
            PendingIntentFlags.Immutable)
            ?? throw new InvalidOperationException(
                "Android could not create the notification PendingIntent.");

        var alarmManager = _context.GetSystemService(
            Context.AlarmService) as AlarmManager
            ?? throw new InvalidOperationException(
                "Android AlarmManager is unavailable.");

        var triggerAtMillis = request.ScheduledAt.ToUnixTimeMilliseconds();

        if (Build.VERSION.SdkInt >= BuildVersionCodes.S &&
            alarmManager.CanScheduleExactAlarms())
        {
            alarmManager.SetExactAndAllowWhileIdle(
                AlarmType.RtcWakeup,
                triggerAtMillis,
                pendingIntent);
        }
        else if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
        {
            alarmManager.SetAndAllowWhileIdle(
                AlarmType.RtcWakeup,
                triggerAtMillis,
                pendingIntent);
        }
        else
        {
            alarmManager.Set(
                AlarmType.RtcWakeup,
                triggerAtMillis,
                pendingIntent);
        }

        return Task.FromResult(request.Id);
    }

    public Task CancelAsync(
        int notificationId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var receiverIntent = new Intent(
            _context,
            typeof(NotificationReceiver));

        var pendingIntent = PendingIntent.GetBroadcast(
            _context,
            notificationId,
            receiverIntent,
            PendingIntentFlags.NoCreate |
            PendingIntentFlags.Immutable);

        if (pendingIntent is not null)
        {
            var alarmManager = _context.GetSystemService(
                Context.AlarmService) as AlarmManager;

            alarmManager?.Cancel(pendingIntent);
            pendingIntent.Cancel();
        }

        NotificationManagerCompat
            .From(_context)
            .Cancel(notificationId);

        return Task.CompletedTask;
    }

    public Task CancelByGroupAsync(
        string groupKey,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupKey);
        cancellationToken.ThrowIfCancellationRequested();

        // Android AlarmManager does not expose scheduled alarms by group.
        // Stored notification schedule metadata is used by the application
        // scheduler to resolve IDs and call CancelAsync for each notification.
        return Task.CompletedTask;
    }

    public Task CancelAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        NotificationManagerCompat
            .From(_context)
            .CancelAll();

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ScheduledNotificationInfo>> GetScheduledAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Android AlarmManager does not provide an API for enumerating alarms.
        // FocusPath maintains its own schedule metadata in local JSON storage.
        IReadOnlyList<ScheduledNotificationInfo> result =
            Array.Empty<ScheduledNotificationInfo>();

        return Task.FromResult(result);
    }

    private void CreateChannels()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O)
        {
            return;
        }

        var manager = _context.GetSystemService(
            Context.NotificationService) as NotificationManager;

        if (manager is null)
        {
            return;
        }

        var commitmentChannel = new NotificationChannel(
            CommitmentChannel,
            "Commitments",
            NotificationImportance.High)
        {
            Description = "Time-sensitive commitment reminders"
        };

        var dailyChannel = new NotificationChannel(
            DailyPlanningChannel,
            "Daily Planning",
            NotificationImportance.Default)
        {
            Description = "Daily planning and Today reminders"
        };

        var habitsChannel = new NotificationChannel(
            HabitsChannel,
            "Habits",
            NotificationImportance.Default)
        {
            Description = "Habit reminders"
        };

        var reviewsChannel = new NotificationChannel(
            ReviewsChannel,
            "Reviews",
            NotificationImportance.Default)
        {
            Description = "Daily and weekly review reminders"
        };

        var systemChannel = new NotificationChannel(
            SystemChannel,
            "System and Backup",
            NotificationImportance.Low)
        {
            Description = "Backup and local system notices"
        };

        manager.CreateNotificationChannel(commitmentChannel);
        manager.CreateNotificationChannel(dailyChannel);
        manager.CreateNotificationChannel(habitsChannel);
        manager.CreateNotificationChannel(reviewsChannel);
        manager.CreateNotificationChannel(systemChannel);
    }

    public static void Show(
        Context context,
        Intent intent)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(intent);

        var notificationId = intent.GetIntExtra("id", 0);
        var title = intent.GetStringExtra("title") ?? "FocusPath";
        var message = intent.GetStringExtra("message")
            ?? "Your planned action is ready.";

        var route = intent.GetStringExtra("route") ?? "/today";

        var launchIntent = context.PackageManager?
            .GetLaunchIntentForPackage(
                context.PackageName ?? string.Empty);

        PendingIntent? openIntent = null;

        if (launchIntent is not null)
        {
            launchIntent.PutExtra("focuspath_route", route);

            openIntent = PendingIntent.GetActivity(
                context,
                notificationId,
                launchIntent,
                PendingIntentFlags.UpdateCurrent |
                PendingIntentFlags.Immutable);
        }

        var notificationBuilder = new NotificationCompat.Builder(
                context,
                CommitmentChannel)
            .SetSmallIcon(
                global::Android.Resource.Drawable.IcMediaPlay)
            .SetContentTitle(title)
            .SetContentText(message)
            .SetStyle(
                new NotificationCompat.BigTextStyle()
                    .BigText(message))
            .SetAutoCancel(true)
            .SetPriority(NotificationCompat.PriorityHigh)
            .SetCategory(NotificationCompat.CategoryReminder);

        if (openIntent is not null)
        {
            notificationBuilder.SetContentIntent(openIntent);
        }

        var notification = notificationBuilder.Build();

        NotificationManagerCompat
            .From(context)
            .Notify(notificationId, notification);
    }
}

[BroadcastReceiver(
    Enabled = true,
    Exported = false)]
public sealed class NotificationReceiver : BroadcastReceiver
{
    public override void OnReceive(
        Context? context,
        Intent? intent)
    {
        if (context is null || intent is null)
        {
            return;
        }

        AndroidLocalNotificationService.Show(
            context,
            intent);
    }
}

[BroadcastReceiver(
    Enabled = true,
    Exported = true,
    DirectBootAware = false)]
[IntentFilter(
[
    Intent.ActionBootCompleted,
    Intent.ActionMyPackageReplaced
])]
public sealed class BootReceiver : BroadcastReceiver
{
    public override void OnReceive(
        Context? context,
        Intent? intent)
    {
        // Android does not preserve AlarmManager alarms after reboot.
        // FocusPath rebuilds reminder schedules through app-start
        // reconciliation when the application is next opened.
    }
}
#endif