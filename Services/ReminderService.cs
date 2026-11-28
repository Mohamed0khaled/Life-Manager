using LifeManager.Data;
using LifeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeManager.Services;

public class ReminderService(IDbContextFactory<AppDbContext> factory)
{
    public async Task<List<Reminder>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Reminders
            .AsNoTracking()
            .OrderBy(r => r.IsCompleted)
            .ThenBy(r => r.DueAt)
            .ToListAsync();
    }

    public async Task AddAsync(string title, string? notes, DateTime dueAt, RepeatKind repeat, Priority priority)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.Reminders.Add(new Reminder
        {
            Title = title.Trim(),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            DueAt = dueAt,
            Repeat = repeat,
            Priority = priority
        });
        await db.SaveChangesAsync();
    }

    /// <summary>Completes a reminder. Repeating reminders roll forward to their next occurrence instead.</summary>
    public async Task CompleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var r = await db.Reminders.FindAsync(id);
        if (r is null) return;

        if (r.Repeat == RepeatKind.None)
        {
            r.IsCompleted = true;
            r.CompletedAt = DateTime.Now;
        }
        else
        {
            r.DueAt = NextOccurrence(r.DueAt, r.Repeat, DateTime.Now);
            r.NotifiedAt = null;
        }
        await db.SaveChangesAsync();
    }

    public async Task ReopenAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var r = await db.Reminders.FindAsync(id);
        if (r is null) return;
        r.IsCompleted = false;
        r.CompletedAt = null;
        r.NotifiedAt = null;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Reminders.Where(r => r.Id == id).ExecuteDeleteAsync();
    }

    /// <summary>Returns reminders that just became due and marks them as notified.</summary>
    public async Task<List<Reminder>> ClaimDueAsync(DateTime now)
    {
        await using var db = await factory.CreateDbContextAsync();
        var due = await db.Reminders
            .Where(r => !r.IsCompleted && r.NotifiedAt == null && r.DueAt <= now)
            .ToListAsync();

        foreach (var r in due)
            r.NotifiedAt = now;

        if (due.Count > 0)
            await db.SaveChangesAsync();

        return due;
    }

    private static DateTime NextOccurrence(DateTime due, RepeatKind kind, DateTime now)
    {
        var next = due;
        do
        {
            next = kind switch
            {
                RepeatKind.Daily => next.AddDays(1),
                RepeatKind.Weekly => next.AddDays(7),
                RepeatKind.Monthly => next.AddMonths(1),
                _ => next
            };
        } while (next <= now && kind != RepeatKind.None);

        return next;
    }
}
