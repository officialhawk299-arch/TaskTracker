using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>A report that can be opened in a spreadsheet.</summary>
public class CsvReportFormatter : IReportFormatter
{
    public string FileExtension => "csv";

    public string Format(TaskReport report)
    {
        var csv = new StringBuilder();
        csv.AppendLine("Section,Id,Kind,Title,Project,Assignee,DueDate,Priority,Status,Details");
        AddRows(csv, "Overdue", report.Overdue);
        AddRows(csv, "Upcoming", report.Upcoming);
        return csv.ToString();
    }

    private static void AddRows(StringBuilder csv, string section, IReadOnlyList<TaskItem> tasks)
    {
        foreach (TaskItem task in tasks)
        {
            string[] cells =
            [
                section, task.Id.ToString(), task.Kind.ToString(), task.Title, task.Project, task.Assignee,
                task.DueDate.ToString("yyyy-MM-dd"), task.Priority.ToString(), task.State.ToString(),
                task.DescribeExtra()
            ];
            csv.AppendLine(string.Join(",", cells.Select(Quote)));
        }
    }

    // Quotes keep commas inside a title from being read as a new column.
    private static string Quote(string cell) => $"\"{cell.Replace("\"", "\"\"")}\"";
}
