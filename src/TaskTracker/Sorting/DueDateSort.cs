using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>Earliest deadline first.</summary>
public class DueDateSort : ITaskSortStrategy
{
    public string Name => "Due date (earliest first)";

    public int Compare(TaskItem? x, TaskItem? y) =>
        Comparer<DateOnly?>.Default.Compare(x?.DueDate, y?.DueDate);
}
