namespace LifeManager.Services;

/// <summary>Polls every 15 seconds for reminders that have just become due.</summary>
public class ReminderWorker(
    ReminderService reminders,
    ReminderNotifier notifier,
    ILogger<ReminderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));

        try
        {
            do
            {
                try
                {
                    foreach (var reminder in await reminders.ClaimDueAsync(DateTime.Now))
                        notifier.Raise(reminder);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Checking for due reminders failed");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // normal shutdown
        }
    }
}
