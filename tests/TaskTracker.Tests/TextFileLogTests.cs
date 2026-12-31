using TaskTracker.Logging;

namespace TaskTracker.Tests;

[TestClass]
public class TextFileLogTests
{
    private string _folder = "";

    [TestInitialize]
    public void CreateFolder() => _folder = Directory.CreateTempSubdirectory("tasktracker-").FullName;

    [TestCleanup]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [TestMethod]
    public void Write_AddsOneLinePerEntry()
    {
        string path = Path.Combine(_folder, "log.txt");
        var log = new TextFileLog(path);
        log.Info("Added task 1");
        log.Error("Two\nlines");

        string[] lines = File.ReadAllLines(path);
        Assert.HasCount(2, lines);
        Assert.EndsWith("[INFO] Added task 1", lines[0]);
        Assert.EndsWith("[ERROR] Two lines", lines[1]);
    }

    [TestMethod]
    public void Write_WhenFileCannotBeOpened_RecordsErrorInsteadOfCrashing()
    {
        var log = new TextFileLog(_folder); // a folder, not a file
        log.Info("Hello");
        Assert.IsNotNull(log.LastError);
    }
}
