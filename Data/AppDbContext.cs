using LifeManager.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeManager.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitCheckIn> CheckIns => Set<HabitCheckIn>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Habit>().Property(h => h.Name).HasMaxLength(100);

        b.Entity<HabitCheckIn>()
            .HasOne(c => c.Habit)
            .WithMany(h => h.CheckIns)
            .HasForeignKey(c => c.HabitId)
            .OnDelete(DeleteBehavior.Cascade);

        // One check-in per habit per day.
        b.Entity<HabitCheckIn>()
            .HasIndex(c => new { c.HabitId, c.Date })
            .IsUnique();

        b.Entity<Reminder>().Property(r => r.Title).HasMaxLength(200);
    }
}
