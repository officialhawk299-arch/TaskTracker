using TaskTracker.Models;
using TaskTracker.Reports;

namespace TaskTracker.Tests;

[TestClass]
public class ReportFormatterTests
{
    private static readonly DateOnly Today = new(2027, 1, 10);

    private static readonly TaskReport Report = new(Today, 7,
        new Dictionary<TaskState, int> { [TaskState.ToDo] = 1 },
        [new BugTask(3, "Fix \"Save\", now", "Website", "Sam", Today.AddDays(-2), TaskPriority.High, BugSeverity.Major)],
        []);

    [TestMethod]
    public void Text_ShowsOverdueTasksAndEmptySections()
    {
        string text = new TextReportFormatter().Format(Report);
        Assert.Contains("OVERDUE (1)", text);
        Assert.Contains("#3 Fix \"Save\", now", text);
        Assert.Contains("DUE IN THE NEXT 7 DAYS (0)", text);
    }

    [TestMethod]
    public void Csv_QuotesCommasAndSpeechMarks()
    {
        string csv = new CsvReportFormatter().Format(Report);
        Assert.Contains("\"Fix \"\"Save\"\", now\"", csv);
    }
}
