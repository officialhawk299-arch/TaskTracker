namespace TaskTracker.Reports;

/// <summary>Turns a report into text in one particular format.</summary>
public interface IReportFormatter
{
    string FileExtension { get; }
    string Format(TaskReport report);
}
