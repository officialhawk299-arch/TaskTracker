using System.Text.Json.Serialization;

namespace TaskTracker.Models;

/// <summary>An everyday task with no extra details.</summary>
public sealed class GeneralTask(int id, string title, string project, string assignee,
    DateOnly dueDate, TaskPriority priority, TaskState state = TaskState.ToDo)
    : TaskItem(id, title, project, assignee, dueDate, priority, state)
{
    [JsonIgnore]
    public override TaskKind Kind => TaskKind.General;

    public override string DescribeExtra() => "-";
}
