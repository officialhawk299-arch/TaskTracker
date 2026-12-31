using System.Text.Json.Serialization;
using TaskTracker.Exceptions;

namespace TaskTracker.Models;

/// <summary>A new piece of functionality, with an estimate of the work involved.</summary>
public sealed class FeatureTask : TaskItem
{
    private const int LargeFeatureHours = 16;

    public int EstimatedHours { get; }

    [JsonIgnore]
    public override TaskKind Kind => TaskKind.Feature;

    public FeatureTask(int id, string title, string project, string assignee, DateOnly dueDate,
        TaskPriority priority, int estimatedHours, TaskState state = TaskState.ToDo)
        : base(id, title, project, assignee, dueDate, priority, state)
    {
        if (estimatedHours <= 0)
            throw new InvalidTaskException("Estimated hours must be 1 or more.");
        EstimatedHours = estimatedHours;
    }

    /// <summary>Large features need starting earlier, so they score slightly higher.</summary>
    protected override int ExtraUrgency() => EstimatedHours >= LargeFeatureHours ? 5 : 0;

    public override string DescribeExtra() => $"Estimate: {EstimatedHours}h";
}
