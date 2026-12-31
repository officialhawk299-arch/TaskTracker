using System.Text.Json.Serialization;
using TaskTracker.Exceptions;

namespace TaskTracker.Models;

/// <summary>
/// Base class for every kind of task. It protects its own data: values can only be
/// changed through methods that check the rules first.
/// </summary>
// These attributes write a "kind" label into the JSON so the right subclass is rebuilt on loading.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(GeneralTask), "general")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItem : IIdentifiable
{
    public const int MaxTitleLength = 80;

    public int Id { get; }
    public string Title { get; private set; }
    public string Project { get; private set; }
    public string Assignee { get; private set; }
    public DateOnly DueDate { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskState State { get; private set; }

    /// <summary>
    /// The kind of task, chosen by each subclass. Each override needs its own [JsonIgnore]
    /// because the attribute is not inherited, and "kind" is already used as the JSON type label.
    /// </summary>
    [JsonIgnore]
    public abstract TaskKind Kind { get; }

    protected TaskItem(int id, string title, string project, string assignee,
        DateOnly dueDate, TaskPriority priority, TaskState state)
    {
        if (id <= 0)
            throw new InvalidTaskException("A task ID must be 1 or more.");
        if (!Enum.IsDefined(state))
            throw new InvalidTaskException("The task status is not recognised.");

        Id = id;
        State = state;
        Title = CheckTitle(title);
        Project = CheckText(project, "Project");
        Assignee = CheckText(assignee, "Assignee");
        Priority = CheckPriority(priority);
        DueDate = dueDate;
    }

    /// <summary>Changes the editable details. Nothing changes if any value is invalid.</summary>
    public void UpdateDetails(string title, string project, string assignee,
        DateOnly dueDate, TaskPriority priority)
    {
        // Check everything before assigning, so a failed update cannot leave the task half changed.
        string newTitle = CheckTitle(title);
        string newProject = CheckText(project, "Project");
        string newAssignee = CheckText(assignee, "Assignee");
        TaskPriority newPriority = CheckPriority(priority);

        Title = newTitle;
        Project = newProject;
        Assignee = newAssignee;
        Priority = newPriority;
        DueDate = dueDate;
    }

    /// <summary>Moves the task to another status, if that move is allowed.</summary>
    public void ChangeState(TaskState newState)
    {
        if (!CanMoveTo(newState))
            throw new InvalidTaskException($"A task cannot move from {State} to {newState}.");
        State = newState;
    }

    /// <summary>Work must be started before it is finished, and finished work can be reopened.</summary>
    public bool CanMoveTo(TaskState newState) => (State, newState) switch
    {
        (TaskState.ToDo, TaskState.InProgress) => true,
        (TaskState.InProgress, TaskState.ToDo) => true,
        (TaskState.InProgress, TaskState.Done) => true,
        (TaskState.Done, TaskState.InProgress) => true,
        _ => false
    };

    public bool IsOverdue(DateOnly today) => State != TaskState.Done && DueDate < today;

    public bool IsDueWithin(int days, DateOnly today) =>
        State != TaskState.Done && DueDate >= today && DueDate <= today.AddDays(days);

    /// <summary>
    /// A score for how urgently the task needs attention. The shared part is worked out here
    /// and each subclass adds its own part through <see cref="ExtraUrgency"/>.
    /// </summary>
    public int GetUrgency(DateOnly today)
    {
        if (State == TaskState.Done)
            return 0;

        int score = (int)Priority * 10;
        if (IsOverdue(today))
            score += 30;
        else if (IsDueWithin(3, today))
            score += 15;
        return score + ExtraUrgency();
    }

    /// <summary>Extra urgency for this kind of task. The default is none.</summary>
    protected virtual int ExtraUrgency() => 0;

    /// <summary>The details that only this kind of task has, as text for the screen and reports.</summary>
    public abstract string DescribeExtra();

    private static string CheckTitle(string title)
    {
        string checkedTitle = CheckText(title, "Title");
        if (checkedTitle.Length > MaxTitleLength)
            throw new InvalidTaskException($"Title must be {MaxTitleLength} characters or fewer.");
        return checkedTitle;
    }

    private static string CheckText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidTaskException($"{fieldName} cannot be empty.");
        return value.Trim();
    }

    private static TaskPriority CheckPriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new InvalidTaskException("The priority is not recognised.");
        return priority;
    }
}
