using TaskTracker.Models;

namespace TaskTracker.Factories;

/// <summary>
/// The values a user enters for a new task. Severity is only used for bugs and
/// EstimatedHours only for features.
/// </summary>
public record TaskDetails(
    string Title,
    string Project,
    string Assignee,
    DateOnly DueDate,
    TaskPriority Priority,
    BugSeverity Severity = BugSeverity.Minor,
    int EstimatedHours = 1);
