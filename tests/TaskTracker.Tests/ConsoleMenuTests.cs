namespace TaskTracker.Tests;

/// <summary>Uses each menu option the way a person would, with typed answers supplied as text.</summary>
[TestClass]
public class ConsoleMenuTests
{
    private string _folder = "";
    private string LogText => File.ReadAllText(Path.Combine(_folder, "activity-log.txt"));

    [TestInitialize]
    public void CreateFolderWithThreeTasks()
    {
        _folder = Directory.CreateTempSubdirectory("tasktracker-").FullName;
        Run("1", "1", "Write notes", "Website", "Sam", "2001-03-03", "1",
            "1", "2", "Fix login", "Website", "Asha", "2001-01-01", "2", "3",
            "1", "3", "Dark mode", "Mobile", "Ben", "2001-02-02", "4", "20", "0");
    }

    [TestCleanup]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    private string Run(params string[] answers)
    {
        var output = new StringWriter();
        TrackerApp.Run(_folder, new StringReader(string.Join('\n', answers)), output);
        return output.ToString();
    }

    private static void AssertOrder(string screen, params string[] titles)
    {
        int[] positions = [.. titles.Select(title => screen.IndexOf(title, StringComparison.Ordinal))];
        Assert.DoesNotContain(-1, positions);
        CollectionAssert.AreEqual(positions.Order().ToArray(), positions);
    }

    [TestMethod]
    [DataRow("1", "Fix login", "Dark mode", "Write notes")]
    [DataRow("2", "Dark mode", "Fix login", "Write notes")]
    public void SortTasks_ShowsTasksInTheChosenOrder(string order, string first, string second, string third) =>
        AssertOrder(Run("9", order, "0"), first, second, third);

    [TestMethod]
    public void EditTask_KeepsValuesLeftBlankAndLogsTheChange()
    {
        string screen = Run("4", "1", "", "", "Ben", "", "", "2", "0");
        Assert.Contains("Saved.", screen);
        Assert.Contains("assignee \"Sam\" -> \"Ben\"", LogText);
        Assert.DoesNotContain("title \"", LogText);
    }

    [TestMethod]
    public void ChangeStatus_RejectsSkippingAStepAndUpdatesTheStatusList()
    {
        Assert.Contains("Problem: A task cannot move from ToDo to Done.", Run("5", "1", "3", "0"));
        Assert.Contains("Task 1 is now InProgress.", Run("5", "1", "2", "0"));

        string inProgress = Run("3", "2", "0");
        Assert.Contains("Write notes", inProgress);
        Assert.DoesNotContain("Fix login", inProgress);
    }

    [TestMethod]
    public void DeleteTask_OnlyDeletesWhenConfirmed()
    {
        Assert.Contains("Kept.", Run("6", "1", "n", "0"));
        Assert.Contains("Write notes", Run("2", "0"));
        Assert.Contains("Deleted.", Run("6", "1", "y", "0"));
        Assert.DoesNotContain("Write notes", Run("2", "0"));
    }

    [TestMethod]
    public void FindAndSearch_ShowMatchesAndReportAnUnknownId()
    {
        Assert.Contains("Fix login", Run("7", "2", "0"));
        Assert.Contains("There is no task with ID 99.", Run("7", "99", "0"));
        string found = Run("8", "mobile", "0");
        Assert.Contains("Dark mode", found);
        Assert.DoesNotContain("Fix login", found);
    }

    [TestMethod]
    public void WrongAnswers_AreAskedForAgain_AndCancelGoesBack()
    {
        string screen = Run("abc", "99", "1", "7", "1", "Title", "Website", "Sam", "2027-02-30", "cancel", "0");
        Assert.Contains("Please enter a number from 0 to 12.", screen);
        Assert.Contains("Please enter a real date", screen);
        Assert.Contains("Cancelled.", screen);
        Assert.DoesNotContain("Added task", screen);
    }

    [TestMethod]
    public void ShowDeadlines_ListsOverdueTasksEarliestFirst()
    {
        string screen = Run("10", "0");
        AssertOrder(screen, "Overdue:", "Fix login", "Dark mode", "Write notes", "Due in the next 7 days:", "No tasks to show.");
    }

    [TestMethod]
    [DataRow("1", "txt", "OVERDUE (3)")]
    [DataRow("2", "csv", "\"Overdue\",\"2\",\"Bug\",\"Fix login\"")]
    public void ExportReport_WritesAFileWithTheRealTasks(string choice, string extension, string expected)
    {
        Assert.Contains("Report saved to", Run("11", choice, "0"));
        string[] files = Directory.GetFiles(_folder, $"report-*.{extension}");
        Assert.HasCount(1, files);
        Assert.Contains(expected, File.ReadAllText(files[0]));
        Assert.Contains($"Exported {Path.GetFileName(files[0])}", LogText);
    }

    [TestMethod]
    public void CompareSorts_CountsComparisonsOnTheSavedTasks()
    {
        // In ID order the dates are 3, 1, 2. By hand: both methods need three comparisons.
        string screen = Run("12", "1", "0");
        Assert.Contains("Comparisons needed to sort 3 tasks:", screen);
        Assert.Contains("Merge sort (hand-written):     3", screen);
        Assert.Contains("Insertion sort (hand-written): 3", screen);
    }
}
