using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>Most important first. Tasks with the same priority are ordered by deadline.</summary>
public class PrioritySort : ITaskSortStrategy
{
    private readonly DueDateSort _byDueDate = new();

    public string Name => "Priority (highest first)";

    public int Compare(TaskItem? x, TaskItem? y)
    {
        // y before x gives descending order.
        int byPriority = Comparer<TaskPriority?>.Default.Compare(y?.Priority, x?.Priority);
        return byPriority != 0 ? byPriority : _byDueDate.Compare(x, y);
    }
}
