using TaskTracker.Algorithms;
using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Models;
using TaskTracker.Sorting;
using TaskTracker.Storage;

namespace TaskTracker.Services;

/// <summary>
/// The main operations of the program. It depends on interfaces, so tests can swap the real
/// file storage for a fake one.
/// </summary>
public class TaskService(
    IRepository<TaskItem> repository,
    IDataStore<TaskItem> store,
    IIdSequence ids,
    TaskItemFactory factory,
    TimeProvider clock)
{
    private readonly List<ITaskObserver> _observers = [];

    public DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public void Subscribe(ITaskObserver observer) => _observers.Add(observer);

    /// <summary>Reads the saved tasks. Call once, when the program starts.</summary>
    public void Load()
    {
        foreach (TaskItem task in store.Load())
            repository.Add(task);
    }

    public TaskItem AddTask(TaskKind kind, TaskDetails details)
    {
        // The ID is only marked as used once the details have passed the checks.
        TaskItem task = factory.Create(kind, ids.Next(HighestId()), details);
        ids.MarkUsed(task.Id);
        repository.Add(task);
        SaveAndNotify($"Added {kind} task {task.Id} \"{task.Title}\" for {task.Assignee}");
        return task;
    }

    public void UpdateTask(int id, string title, string project, string assignee,
        DateOnly dueDate, TaskPriority priority)
    {
        TaskItem task = GetById(id);
        // Keep the old values, so the log can say exactly what changed.
        var before = (task.Title, task.Project, task.Assignee, task.DueDate, task.Priority);
        task.UpdateDetails(title, project, assignee, dueDate, priority);

        var changes = new List<string>();
        AddChange(changes, "title", before.Title, task.Title);
        AddChange(changes, "project", before.Project, task.Project);
        AddChange(changes, "assignee", before.Assignee, task.Assignee);
        AddChange(changes, "due date", $"{before.DueDate:yyyy-MM-dd}", $"{task.DueDate:yyyy-MM-dd}");
        AddChange(changes, "priority", before.Priority.ToString(), task.Priority.ToString());
        SaveAndNotify($"Updated task {id} \"{task.Title}\": " +
            (changes.Count == 0 ? "nothing changed" : string.Join(", ", changes)));
    }

    public void ChangeState(int id, TaskState newState)
    {
        TaskItem task = GetById(id);
        TaskState oldState = task.State;
        task.ChangeState(newState);
        SaveAndNotify($"Moved task {id} from {oldState} to {newState}");
    }

    public void DeleteTask(int id)
    {
        TaskItem task = GetById(id);
        repository.Remove(id);
        SaveAndNotify($"Deleted task {id} \"{task.Title}\"");
    }

    public List<TaskItem> GetAll() => repository.GetAll();

    /// <summary>Finds one task with binary search. The repository keeps tasks in ID order.</summary>
    public TaskItem GetById(int id) =>
        SearchAlgorithms.BinarySearchById(repository.GetAll(), id) ?? throw new TaskNotFoundException(id);

    /// <summary>Finds tasks whose title, project or assignee contains the text, ignoring case.</summary>
    public List<TaskItem> SearchText(string text)
    {
        string wanted = text.Trim();
        return SearchAlgorithms.LinearSearch(repository.GetAll(), task =>
            task.Title.Contains(wanted, StringComparison.CurrentCultureIgnoreCase)
            || task.Project.Contains(wanted, StringComparison.CurrentCultureIgnoreCase)
            || task.Assignee.Contains(wanted, StringComparison.CurrentCultureIgnoreCase));
    }

    public List<TaskItem> GetByState(TaskState state) =>
        SearchAlgorithms.LinearSearch(repository.GetAll(), task => task.State == state);

    public List<TaskItem> GetSorted(ITaskSortStrategy strategy) =>
        SortAlgorithms.MergeSort(repository.GetAll(), strategy);

    public List<TaskItem> GetOverdue() => SortByDueDate(task => task.IsOverdue(Today));

    public List<TaskItem> GetUpcoming(int days) => SortByDueDate(task => task.IsDueWithin(days, Today));

    private List<TaskItem> SortByDueDate(Predicate<TaskItem> matches) =>
        SortAlgorithms.MergeSort(SearchAlgorithms.LinearSearch(repository.GetAll(), matches), new DueDateSort());

    private static void AddChange(List<string> changes, string field, string before, string after)
    {
        if (before != after)
            changes.Add($"{field} \"{before}\" -> \"{after}\"");
    }

    private int HighestId() => repository.Count == 0 ? 0 : repository.GetAll()[^1].Id;

    /// <summary>
    /// Saves after every change, so little is lost if the program closes suddenly. If saving
    /// fails, the change stays in memory and is written by the next save that works.
    /// </summary>
    private void SaveAndNotify(string description)
    {
        store.Save(repository.GetAll());
        foreach (ITaskObserver observer in _observers)
            observer.OnTaskChanged(description);
    }
}
