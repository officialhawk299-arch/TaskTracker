using System.Text.Json.Serialization;
using TaskTracker.Exceptions;

namespace TaskTracker.Models;

/// <summary>A fault that needs fixing. Worse bugs are more urgent.</summary>
public sealed class BugTask : TaskItem
{
    public BugSeverity Severity { get; }

    [JsonIgnore]
    public override TaskKind Kind => TaskKind.Bug;

    public BugTask(int id, string title, string project, string assignee, DateOnly dueDate,
        TaskPriority priority, BugSeverity severity, TaskState state = TaskState.ToDo)
        : base(id, title, project, assignee, dueDate, priority, state)
    {
        if (!Enum.IsDefined(severity))
            throw new InvalidTaskException("The bug severity is not recognised.");
        Severity = severity;
    }

    protected override int ExtraUrgency() => (int)Severity * 5;

    public override string DescribeExtra() => $"Severity: {Severity}";
}
