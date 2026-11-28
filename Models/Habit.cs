namespace LifeManager.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Icon { get; set; } = "✅";

    /// <summary>How many days per week you aim to do this habit (1-7).</summary>
    public int TargetDaysPerWeek { get; set; } = 7;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsArchived { get; set; }

    public List<HabitCheckIn> CheckIns { get; set; } = new();
}

public class HabitCheckIn
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public Habit? Habit { get; set; }
    public DateOnly Date { get; set; }
}
