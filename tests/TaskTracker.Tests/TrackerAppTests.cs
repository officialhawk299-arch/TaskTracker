namespace TaskTracker.Tests;

/// <summary>Runs the whole program with typed answers supplied as text.</summary>
[TestClass]
public class TrackerAppTests
{
    private string _folder = "";
    private string TasksPath => Path.Combine(_folder, "tasks.json");
    private string LogText => File.ReadAllText(Path.Combine(_folder, "activity-log.txt"));

    [TestInitialize]
    public void CreateFolder() => _folder = Directory.CreateTempSubdirectory("tasktracker-").FullName;

    [TestCleanup]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    private (int ExitCode, string Screen) Run(params string[] answers)
    {
        var output = new StringWriter();
        int exitCode = TrackerApp.Run(_folder, new StringReader(string.Join('\n', answers)), output);
        return (exitCode, output.ToString());
    }

    private static readonly string[] AddGeneralTask =
        ["1", "1", "Write notes", "Website", "Sam", "2027-01-31", "2"];

    [TestMethod]
    public void TasksAreStillThereAfterRestart()
    {
        Run([.. AddGeneralTask, "0"]);
        Assert.Contains("Write notes", Run("2", "0").Screen);
    }

    [TestMethod]
    public void LongTitle_IsAskedForAgainStraightAway()
    {
        string screen = Run("1", "1", new string('x', 81), "Short title", "Website", "Sam", "2027-01-31", "2", "0").Screen;
        Assert.Contains("Please use 80 characters or fewer. You typed 81.", screen);
        Assert.Contains("Added task 1.", screen);
    }

    [TestMethod]
    public void DeletedId_IsNotReusedAfterRestart()
    {
        Run([.. AddGeneralTask, "6", "1", "y", "0"]);
        Assert.Contains("Added task 2.", Run([.. AddGeneralTask, "0"]).Screen);
    }

    [TestMethod]
    public void DamagedIdFile_FallsBackToTheSavedTasks()
    {
        Run([.. AddGeneralTask, "0"]);
        File.WriteAllText(Path.Combine(_folder, "last-id.txt"), "abc");
        Assert.Contains("Added task 2.", Run([.. AddGeneralTask, "0"]).Screen);
    }

    [TestMethod]
    public void InputEndingEarly_ClosesTheProgramNormally()
    {
        (int exitCode, string screen) = Run("1", "1", "Half a task");
        Assert.AreEqual(0, exitCode);
        Assert.Contains("Goodbye.", screen);
        Assert.IsFalse(File.Exists(TasksPath));
    }

    [TestMethod]
    public void DamagedFile_StartsEmptyAndKeepsBackup()
    {
        File.WriteAllText(TasksPath, "{ broken");
        (int exitCode, string screen) = Run([.. AddGeneralTask, "0"]);

        Assert.AreEqual(0, exitCode);
        Assert.Contains("Starting with an empty task list.", screen);
        Assert.HasCount(1, Directory.GetFiles(_folder, "*.corrupt-*"));
    }

    [TestMethod]
    public void LockedFile_ClosesWithoutOverwritingIt()
    {
        File.WriteAllText(TasksPath, "[]");
        using (new FileStream(TasksPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            (int exitCode, string screen) = Run([.. AddGeneralTask, "0"]);
            Assert.AreEqual(1, exitCode);
            Assert.Contains("will close", screen);
        }
        Assert.AreEqual("[]", File.ReadAllText(TasksPath));
    }

    [TestMethod]
    public void FailedSave_IsShownAndLogged()
    {
        Directory.CreateDirectory(TasksPath); // a folder in the way makes saving fail
        string screen = Run([.. AddGeneralTask, "0"]).Screen;
        Assert.Contains("Problem: Could not save", screen);
        Assert.Contains("[ERROR] Could not save", LogText);
    }

    [TestMethod]
    public void UnexpectedError_IsLoggedAndClosesWithAMessage()
    {
        var output = new StringWriter();
        int exitCode = TrackerApp.Run(_folder, new BrokenReader(), output);

        Assert.AreEqual(1, exitCode);
        Assert.Contains("Something unexpected went wrong", output.ToString());
        Assert.Contains("[ERROR] Unexpected NotSupportedException: Keyboard fault", LogText);
    }

    /// <summary>Stands in for a fault that the program does not expect.</summary>
    private sealed class BrokenReader : TextReader
    {
        public override string? ReadLine() => throw new NotSupportedException("Keyboard fault");
    }
}
