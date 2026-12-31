using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>Highest urgency score first. Each kind of task works out its own score.</summary>
public class UrgencySort(DateOnly today) : ITaskSortStrategy
{
    public string Name => "Urgency score (highest first)";

    public int Compare(TaskItem? x, TaskItem? y) =>
        Comparer<int?>.Default.Compare(y?.GetUrgency(today), x?.GetUrgency(today));
}
