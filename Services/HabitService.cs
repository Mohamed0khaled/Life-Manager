using LifeManager.Data;
using LifeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeManager.Services;

public record DayMark(DateOnly Date, bool Done);

public record HabitView(
    Habit Habit,
    bool DoneToday,
    int CurrentStreak,
    int BestStreak,
    int WeekCount,
    IReadOnlyList<DayMark> Last7);

public class HabitService(IDbContextFactory<AppDbContext> factory)
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    public async Task<List<HabitView>> GetViewsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var habits = await db.Habits
            .AsNoTracking()
            .Where(h => !h.IsArchived)
            .Include(h => h.CheckIns)
            .OrderBy(h => h.Name)
            .ToListAsync();

        return habits.Select(Build).ToList();
    }

    public async Task AddAsync(string name, string? description, string icon, int targetDaysPerWeek)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.Habits.Add(new Habit
        {
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Icon = string.IsNullOrWhiteSpace(icon) ? "✅" : icon.Trim(),
            TargetDaysPerWeek = Math.Clamp(targetDaysPerWeek, 1, 7)
        });
        await db.SaveChangesAsync();
    }

    public async Task ToggleAsync(int habitId, DateOnly date)
    {
        await using var db = await factory.CreateDbContextAsync();
        var existing = await db.CheckIns.FirstOrDefaultAsync(c => c.HabitId == habitId && c.Date == date);
        if (existing is null)
            db.CheckIns.Add(new HabitCheckIn { HabitId = habitId, Date = date });
        else
            db.CheckIns.Remove(existing);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int habitId)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Habits.Where(h => h.Id == habitId).ExecuteDeleteAsync();
    }

    private static HabitView Build(Habit h)
    {
        var dates = h.CheckIns.Select(c => c.Date).ToHashSet();
        var today = Today;
        var doneToday = dates.Contains(today);

        // Current streak: consecutive days ending today (or yesterday if today isn't done yet).
        var cursor = doneToday ? today : today.AddDays(-1);
        var current = 0;
        while (dates.Contains(cursor))
        {
            current++;
            cursor = cursor.AddDays(-1);
        }

        // Best streak ever.
        var best = 0;
        var run = 0;
        DateOnly? prev = null;
        foreach (var d in dates.OrderBy(d => d))
        {
            run = prev is not null && d == prev.Value.AddDays(1) ? run + 1 : 1;
            best = Math.Max(best, run);
            prev = d;
        }

        // This week (Monday-Sunday).
        var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var weekEnd = weekStart.AddDays(6);
        var weekCount = dates.Count(d => d >= weekStart && d <= weekEnd);

        var last7 = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(i - 6))
            .Select(d => new DayMark(d, dates.Contains(d)))
            .ToList();

        return new HabitView(h, doneToday, current, best, weekCount, last7);
    }
}
