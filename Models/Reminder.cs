namespace LifeManager.Models;

public enum RepeatKind
{
    None,
    Daily,
    Weekly,
    Monthly
}

public enum Priority
{
    Low,
    Normal,
    High
}

public class Reminder
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Notes { get; set; }
    public DateTime DueAt { get; set; }
    public RepeatKind Repeat { get; set; } = RepeatKind.None;
    public Priority Priority { get; set; } = Priority.Normal;

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }

    /// <summary>Set when the due-notification has been raised, so it only fires once per occurrence.</summary>
    public DateTime? NotifiedAt { get; set; }
}
