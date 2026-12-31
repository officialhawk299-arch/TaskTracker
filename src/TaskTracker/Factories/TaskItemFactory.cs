using TaskTracker.Exceptions;
using TaskTracker.Models;

namespace TaskTracker.Factories;

/// <summary>
/// Factory pattern: the one place that decides which subclass to create, so the menu and
/// the service only need to know about TaskItem.
/// </summary>
public class TaskItemFactory
{
    public TaskItem Create(TaskKind kind, int id, TaskDetails details) => kind switch
    {
        TaskKind.General => new GeneralTask(id, details.Title, details.Project, details.Assignee,
            details.DueDate, details.Priority),
        TaskKind.Bug => new BugTask(id, details.Title, details.Project, details.Assignee,
            details.DueDate, details.Priority, details.Severity),
        TaskKind.Feature => new FeatureTask(id, details.Title, details.Project, details.Assignee,
            details.DueDate, details.Priority, details.EstimatedHours),
        _ => throw new InvalidTaskException("The kind of task is not recognised.")
    };
}
