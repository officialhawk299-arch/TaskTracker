using TaskTracker.Exceptions;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Reports;

/// <summary>Builds the overdue and upcoming report and writes it to a file.</summary>
public class ReportService(TaskService tasks, string folder)
{
    public const int UpcomingDays = 7;

    public TaskReport Build()
    {
        List<TaskItem> all = tasks.GetAll();
        Dictionary<TaskState, int> counts = Enum.GetValues<TaskState>()
            .ToDictionary(state => state, state => all.Count(task => task.State == state));
        return new TaskReport(tasks.Today, UpcomingDays, counts, tasks.GetOverdue(), tasks.GetUpcoming(UpcomingDays));
    }

    /// <summary>Writes the report and returns the path of the new file.</summary>
    public string Export(IReportFormatter formatter)
    {
        string path = Path.Combine(folder, $"report-{DateTime.Now:yyyyMMdd-HHmmss}.{formatter.FileExtension}");
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(path, formatter.Format(Build()));
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not write the report: {ex.Message}", ex);
        }
    }
}
