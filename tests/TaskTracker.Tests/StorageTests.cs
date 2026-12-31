using TaskTracker.Exceptions;
using TaskTracker.Models;
using TaskTracker.Storage;

namespace TaskTracker.Tests;

[TestClass]
public class StorageTests
{
    private string _folder = "";
    private string FilePath => Path.Combine(_folder, "tasks.json");

    [TestInitialize]
    public void CreateFolder() => _folder = Directory.CreateTempSubdirectory("tasktracker-").FullName;

    [TestCleanup]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [TestMethod]
    public void Repository_RejectsDuplicateId()
    {
        var repository = new InMemoryRepository<TaskItem>();
        repository.Add(new GeneralTask(1, "A", "P", "Sam", new DateOnly(2027, 1, 1), TaskPriority.Low));
        Assert.ThrowsExactly<DuplicateIdException>(() =>
            repository.Add(new GeneralTask(1, "B", "P", "Sam", new DateOnly(2027, 1, 1), TaskPriority.Low)));
    }

    [TestMethod]
    public void SaveThenLoad_KeepsTypesAndValues()
    {
        var store = new JsonFileStore<TaskItem>(FilePath);
        store.Save([
            new BugTask(1, "Crash", "Website", "Sam", new DateOnly(2027, 1, 5), TaskPriority.High,
                BugSeverity.Blocker, TaskState.InProgress),
            new FeatureTask(2, "Search", "Website", "Asha", new DateOnly(2027, 2, 1), TaskPriority.Low, 12)
        ]);

        List<TaskItem> loaded = store.Load();

        Assert.HasCount(2, loaded);
        var bug = (BugTask)loaded[0];
        Assert.AreEqual(BugSeverity.Blocker, bug.Severity);
        Assert.AreEqual(TaskState.InProgress, bug.State);
        Assert.AreEqual(new DateOnly(2027, 1, 5), bug.DueDate);
        Assert.AreEqual(12, ((FeatureTask)loaded[1]).EstimatedHours);
    }

    [TestMethod]
    public void Load_MissingFile_ReturnsEmptyList()
    {
        Assert.IsEmpty(new JsonFileStore<TaskItem>(FilePath).Load());
    }

    [TestMethod]
    [DataRow("{ not json")]
    [DataRow("")]
    [DataRow("null")]
    [DataRow("[null]")]
    [DataRow("[{\"id\":1,\"title\":\"No kind\"}]")]
    [DataRow("[{\"kind\":\"general\",\"id\":1,\"title\":\"No due date\",\"project\":\"P\",\"assignee\":\"S\",\"priority\":\"Low\"}]")]
    [DataRow("[{\"kind\":\"general\",\"id\":1,\"title\":\"\",\"project\":\"P\",\"assignee\":\"S\",\"dueDate\":\"2027-01-01\",\"priority\":\"Low\"}]")]
    [DataRow("[{\"kind\":\"general\",\"id\":1,\"title\":\"A\",\"project\":\"P\",\"assignee\":\"S\",\"dueDate\":\"2027-01-01\",\"priority\":\"Low\"},"
        + "{\"kind\":\"general\",\"id\":1,\"title\":\"B\",\"project\":\"P\",\"assignee\":\"S\",\"dueDate\":\"2027-01-01\",\"priority\":\"Low\"}]")]
    public void Load_DamagedFile_ReportsErrorAndKeepsBackup(string content)
    {
        File.WriteAllText(FilePath, content);

        var error = Assert.ThrowsExactly<DataFileException>(
            () => new JsonFileStore<TaskItem>(FilePath).Load());

        string backup = Directory.GetFiles(_folder, "*.corrupt-*").Single();
        Assert.AreEqual(Path.GetFileName(backup), error.BackupName);
        Assert.AreEqual(content, File.ReadAllText(backup));
    }
}
