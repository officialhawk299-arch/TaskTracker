using TaskTracker.Exceptions;
using TaskTracker.Models;

namespace TaskTracker.Tests;

[TestClass]
public class TaskItemTests
{
    private static readonly DateOnly Today = new(2027, 1, 10);

    private static GeneralTask NewTask(DateOnly due, TaskState state = TaskState.ToDo) =>
        new(1, "Write notes", "Website", "Sam", due, TaskPriority.Medium, state);

    [TestMethod]
    public void EmptyTitle_IsRejected()
    {
        Assert.ThrowsExactly<InvalidTaskException>(
            () => new GeneralTask(1, "  ", "Website", "Sam", Today, TaskPriority.Low));
    }

    [TestMethod]
    public void ChangeState_FollowsAllowedMoves()
    {
        var task = NewTask(Today);
        Assert.ThrowsExactly<InvalidTaskException>(() => task.ChangeState(TaskState.Done));

        task.ChangeState(TaskState.InProgress);
        task.ChangeState(TaskState.Done);
        Assert.AreEqual(TaskState.Done, task.State);
    }

    [TestMethod]
    public void FailedUpdate_LeavesTaskUnchanged()
    {
        var task = NewTask(Today);
        Assert.ThrowsExactly<InvalidTaskException>(
            () => task.UpdateDetails("New title", "Website", "", Today, TaskPriority.High));
        Assert.AreEqual("Write notes", task.Title);
        Assert.AreEqual(TaskPriority.Medium, task.Priority);
    }

    [TestMethod]
    public void IsOverdue_IgnoresTodayAndFinishedTasks()
    {
        Assert.IsTrue(NewTask(Today.AddDays(-1)).IsOverdue(Today));
        Assert.IsFalse(NewTask(Today).IsOverdue(Today));
        Assert.IsFalse(NewTask(Today.AddDays(-1), TaskState.Done).IsOverdue(Today));
    }

    [TestMethod]
    public void GetUrgency_DependsOnTheKindOfTask()
    {
        DateOnly later = Today.AddDays(30);
        TaskItem general = NewTask(later);
        TaskItem bug = new BugTask(2, "Crash", "Website", "Sam", later, TaskPriority.Medium, BugSeverity.Blocker);
        TaskItem feature = new FeatureTask(3, "Search", "Website", "Sam", later, TaskPriority.Medium, 20);

        Assert.AreEqual(20, general.GetUrgency(Today));
        Assert.AreEqual(35, bug.GetUrgency(Today));
        Assert.AreEqual(25, feature.GetUrgency(Today));
    }
}
