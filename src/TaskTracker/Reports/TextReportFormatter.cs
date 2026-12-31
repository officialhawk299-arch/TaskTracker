using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>A report for people to read.</summary>
public class TextReportFormatter : IReportFormatter
{
    public string FileExtension => "txt";

    public string Format(TaskReport report)
    {
        var text = new StringBuilder();
        text.AppendLine($"TASK REPORT - {report.Date:yyyy-MM-dd}");
        foreach ((TaskState state, int count) in report.CountByState)
            text.AppendLine($"{state}: {count}");

        AddSection(text, "OVERDUE", report.Overdue);
        AddSection(text, $"DUE IN THE NEXT {report.UpcomingDays} DAYS", report.Upcoming);
        return text.ToString();
    }

    private static void AddSection(StringBuilder text, string heading, IReadOnlyList<TaskItem> tasks)
    {
        text.AppendLine().AppendLine($"{heading} ({tasks.Count})");
        if (tasks.Count == 0)
            text.AppendLine("  None");
        foreach (TaskItem task in tasks)
        {
            text.AppendLine($"  {task.DueDate:yyyy-MM-dd}  #{task.Id} {task.Title} " +
                $"[{task.Project}, {task.Assignee}, {task.Priority}, {task.State}, {task.DescribeExtra()}]");
        }
    }
}
