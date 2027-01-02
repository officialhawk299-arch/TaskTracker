using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Models;
using TaskTracker.Services;
using TaskTracker.Storage;

namespace TaskTracker.Tests;

[TestClass]
public class TaskServiceTests
{
    private readonly FakeStore _store = new();
    private readonly FakeIds _ids = new();
    private readonly RecordingObserver _observer = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(new InMemoryRepository<TaskItem>(), _store, _ids, new TaskItemFactory(), new FixedClock());
        _service.Subscribe(_observer);
    }

    private TaskItem Add(string title, int dueInDays = 5, string assignee = "Sam") =>
        _service.AddTask(TaskKind.General,
            new TaskDetails(title, "Website", assignee, _service.Today.AddDays(dueInDays), TaskPriority.Medium));

    [TestMethod]
    public void AddTask_GivesNewIdSavesAndNotifies()
    {
        Assert.AreEqual(1, Add("First").Id);
        Assert.AreEqual(2, Add("Second").Id);
        Assert.HasCount(2, _store.Saved);
        Assert.AreEqual("Added General task 2 \"Second\" for Sam", _observer.Messages[^1]);
    }

    [TestMethod]
    public void AddTask_WithInvalidDetails_SavesNothing()
    {
        Assert.ThrowsExactly<InvalidTaskException>(() => Add(""));
        Assert.IsEmpty(_service.GetAll());
        Assert.IsEmpty(_observer.Messages);
        Assert.AreEqual(1, Add("Valid").Id);
    }

    [TestMethod]
    public void Load_ThenAdd_ContinuesFromHighestId()
    {
        _store.Saved = [new GeneralTask(7, "Old", "P", "Sam", _service.Today, TaskPriority.Low)];
        _service.Load();
        Assert.AreEqual(8, Add("New").Id);
    }

    [TestMethod]
    public void UpdateAndDelete_ChangeTheStoredTask()
    {
        int id = Add("Draft").Id;
        _service.UpdateTask(id, "Final", "Website", "Asha", _service.Today, TaskPriority.High);
        Assert.AreEqual("Final", _service.GetById(id).Title);

        _service.DeleteTask(id);
        Assert.IsEmpty(_store.Saved);
        Assert.ThrowsExactly<TaskNotFoundException>(() => _service.GetById(id));
    }

    [TestMethod]
    public void UpdateTask_TellsObserversExactlyWhatChanged()
    {
        int id = Add("Draft").Id;
        _service.UpdateTask(id, "Draft", "Website", "Asha", new DateOnly(2027, 1, 20), TaskPriority.Medium);
        Assert.AreEqual("Updated task 1 \"Draft\": assignee \"Sam\" -> \"Asha\", " +
            "due date \"2027-01-15\" -> \"2027-01-20\"", _observer.Messages[^1]);

        _service.UpdateTask(id, "Draft", "Website", "Asha", new DateOnly(2027, 1, 20), TaskPriority.Medium);
        Assert.EndsWith("nothing changed", _observer.Messages[^1]);
    }

    [TestMethod]
    public void SearchText_ChecksTitleAndAssigneeIgnoringCase()
    {
        Add("Fix login");
        Add("Write guide", assignee: "Asha");
        Assert.HasCount(1, _service.SearchText("LOGIN"));
        Assert.HasCount(1, _service.SearchText(" asha "));
        Assert.IsEmpty(_service.SearchText("nothing"));
    }

    [TestMethod]
    public void GetByState_ReturnsOnlyMatchingTasks()
    {
        Add("Waiting");
        int started = Add("Started").Id;
        _service.ChangeState(started, TaskState.InProgress);

        CollectionAssert.AreEqual(new[] { started },
            _service.GetByState(TaskState.InProgress).Select(t => t.Id).ToArray());
        Assert.IsEmpty(_service.GetByState(TaskState.Done));
    }

    [TestMethod]
    public void OverdueAndUpcoming_SplitTasksByDueDate()
    {
        Add("Late", -1);
        Add("Today", 0);
        Add("In a week", 7);
        Add("Later", 8);

        CollectionAssert.AreEqual(new[] { "Late" }, _service.GetOverdue().Select(t => t.Title).ToArray());
        CollectionAssert.AreEqual(new[] { "Today", "In a week" },
            _service.GetUpcoming(7).Select(t => t.Title).ToArray());
    }

    private sealed class FakeStore : IDataStore<TaskItem>
    {
        public List<TaskItem> Saved { get; set; } = [];
        public List<TaskItem> Load() => Saved;
        public void Save(IReadOnlyCollection<TaskItem> items) => Saved = [.. items];
    }

    private sealed class FakeIds : IIdSequence
    {
        private int _lastUsed;
        public int Next(int highestInUse) => Math.Max(_lastUsed, highestInUse) + 1;
        public void MarkUsed(int id) => _lastUsed = id;
    }

    private sealed class RecordingObserver : ITaskObserver
    {
        public List<string> Messages { get; } = [];
        public void OnTaskChanged(string description) => Messages.Add(description);
    }

    private sealed class FixedClock : TimeProvider
    {
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);
    }
}
