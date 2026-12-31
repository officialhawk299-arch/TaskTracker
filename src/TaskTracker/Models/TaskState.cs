namespace TaskTracker.Models;

/// <summary>
/// The stage a task has reached. Named TaskState because .NET already has a type called TaskStatus.
/// </summary>
public enum TaskState
{
    ToDo,
    InProgress,
    Done
}
