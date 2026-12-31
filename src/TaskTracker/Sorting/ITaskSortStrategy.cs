using TaskTracker.Models;

namespace TaskTracker.Sorting;

/// <summary>
/// Strategy pattern: one interchangeable way of ordering tasks. New orders can be added
/// without changing the sorting code or the service.
/// </summary>
public interface ITaskSortStrategy : IComparer<TaskItem>
{
    /// <summary>The name shown in the menu.</summary>
    string Name { get; }
}
