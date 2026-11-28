using LifeManager.Models;

namespace LifeManager.Services;

/// <summary>
/// Bridges the background worker to open Blazor circuits. Components subscribe while alive
/// (and must unsubscribe in Dispose) to show toasts and refresh their lists.
/// </summary>
public class ReminderNotifier
{
    public event Action<Reminder>? ReminderDue;

    public void Raise(Reminder reminder)
    {
        var handlers = ReminderDue;
        if (handlers is null) return;

        foreach (var handler in handlers.GetInvocationList().Cast<Action<Reminder>>())
        {
            try { handler(reminder); }
            catch { /* a disconnected circuit must not break other subscribers */ }
        }
    }
}
