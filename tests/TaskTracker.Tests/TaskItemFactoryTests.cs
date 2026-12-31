using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Models;

namespace TaskTracker.Tests;

[TestClass]
public class TaskItemFactoryTests
{
    private readonly TaskItemFactory _factory = new();

    private static readonly TaskDetails Details = new("Title", "Website", "Sam",
        new DateOnly(2027, 1, 10), TaskPriority.High, BugSeverity.Major, 8);

    [TestMethod]
    [DataRow(TaskKind.General, typeof(GeneralTask))]
    [DataRow(TaskKind.Bug, typeof(BugTask))]
    [DataRow(TaskKind.Feature, typeof(FeatureTask))]
    public void Create_ReturnsTheMatchingSubclass(TaskKind kind, Type expected)
    {
        TaskItem task = _factory.Create(kind, 5, Details);
        Assert.AreEqual(expected, task.GetType());
        Assert.AreEqual(kind, task.Kind);
        Assert.AreEqual(5, task.Id);
    }

    [TestMethod]
    public void Create_RejectsUnknownKind()
    {
        Assert.ThrowsExactly<InvalidTaskException>(() => _factory.Create((TaskKind)99, 1, Details));
    }
}
