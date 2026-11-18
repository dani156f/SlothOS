namespace SlothOS.Api.Features.Tasks;

// Named TaskItem because "Task" clashes with System.Threading.Tasks.Task
public class TaskItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Priority { get; set; } = TaskPriorities.Medium;
    public bool Completed { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class TaskPriorities
{
    public const string Low = "low";
    public const string Medium = "medium";
    public const string High = "high";
}
