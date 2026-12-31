using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>The facts shown in a report, separate from how they are laid out.</summary>
public record TaskReport(
    DateOnly Date,
    int UpcomingDays,
    IReadOnlyDictionary<TaskState, int> CountByState,
    IReadOnlyList<TaskItem> Overdue,
    IReadOnlyList<TaskItem> Upcoming);
