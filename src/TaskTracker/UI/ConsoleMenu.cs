using TaskTracker.Algorithms;
using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Logging;
using TaskTracker.Models;
using TaskTracker.Reports;
using TaskTracker.Services;
using TaskTracker.Sorting;

namespace TaskTracker.UI;

/// <summary>Shows the menu and passes each choice to the service. It holds no task rules itself.</summary>
public class ConsoleMenu
{
    private readonly TaskService _tasks;
    private readonly ReportService _reports;
    private readonly IActivityLog _log;
    private readonly TextWriter _output;
    private readonly InputReader _reader;
    private readonly TaskTablePrinter _table;
    private readonly List<(string Label, Action Run)> _options;

    public ConsoleMenu(TaskService tasks, ReportService reports, IActivityLog log, TextReader input, TextWriter output)
    {
        _tasks = tasks;
        _reports = reports;
        _log = log;
        _output = output;
        _reader = new InputReader(input, output);
        _table = new TaskTablePrinter(output);
        _options =
        [
            ("Add a task", AddTask),
            ("List all tasks", () => Show(_tasks.GetAll())),
            ("List tasks by status", ListByStatus),
            ("Edit a task", EditTask),
            ("Change a task's status", ChangeStatus),
            ("Delete a task", DeleteTask),
            ("Find a task by ID", FindById),
            ("Search by title, project or assignee", SearchText),
            ("Sort tasks", SortTasks),
            ("Show overdue and upcoming tasks", ShowDeadlines),
            ("Export a report", ExportReport),
            ("Compare sorting methods", CompareSorts)
        ];
    }

    /// <summary>Runs until the user chooses Exit.</summary>
    public void Run()
    {
        try
        {
            while (true)
            {
                ShowOptions();
                int choice = _reader.ReadNumber("Choose", 0, _options.Count);
                if (choice == 0)
                    break;
                RunOption(_options[choice - 1].Run);
            }
        }
        catch (InputCancelledException)
        {
            // "cancel" at the main menu means leave the program.
        }
        catch (InputEndedException)
        {
            _output.WriteLine();
        }
        _output.WriteLine("Goodbye.");
    }

    private void ShowOptions()
    {
        _output.WriteLine();
        _output.WriteLine("=== Task & Project Tracker ===");
        for (int i = 0; i < _options.Count; i++)
            _output.WriteLine($"{i + 1,2}. {_options[i].Label}");
        _output.WriteLine(" 0. Exit      (type \"cancel\" at any question to go back)");
    }

    /// <summary>Runs one option. Expected errors are shown and logged, and the menu carries on.</summary>
    private void RunOption(Action option)
    {
        _output.WriteLine();
        try
        {
            option();
        }
        catch (InputCancelledException)
        {
            _output.WriteLine("Cancelled.");
        }
        catch (TrackerException ex)
        {
            _output.WriteLine($"Problem: {ex.Message}");
            _log.Error(ex.Message);
        }

        if (_log.LastError is not null)
            _output.WriteLine($"Warning: the log could not be written. {_log.LastError}");
    }

    private void AddTask()
    {
        var kind = _reader.ReadChoice<TaskKind>("Kind");
        var details = new TaskDetails(
            _reader.ReadText("Title", maxLength: TaskItem.MaxTitleLength),
            _reader.ReadText("Project"),
            _reader.ReadText("Assignee"),
            _reader.ReadDate("Due date"),
            _reader.ReadChoice<TaskPriority>("Priority"));

        if (kind == TaskKind.Bug)
            details = details with { Severity = _reader.ReadChoice<BugSeverity>("Severity") };
        else if (kind == TaskKind.Feature)
            details = details with { EstimatedHours = _reader.ReadNumber("Estimated hours", 1) };

        TaskItem task = _tasks.AddTask(kind, details);
        _output.WriteLine($"Added task {task.Id}.");
    }

    private void ListByStatus() => Show(_tasks.GetByState(_reader.ReadChoice<TaskState>("Status")));

    private void EditTask()
    {
        TaskItem task = AskForTask();
        _output.WriteLine("Press Enter to keep the current value.");
        _tasks.UpdateTask(task.Id,
            _reader.ReadText("Title", task.Title, TaskItem.MaxTitleLength),
            _reader.ReadText("Project", task.Project),
            _reader.ReadText("Assignee", task.Assignee),
            _reader.ReadDate("Due date", task.DueDate),
            _reader.ReadChoice<TaskPriority>("Priority", task.Priority));
        _output.WriteLine("Saved.");
    }

    private void ChangeStatus()
    {
        TaskItem task = AskForTask();
        _tasks.ChangeState(task.Id, _reader.ReadChoice<TaskState>("New status"));
        _output.WriteLine($"Task {task.Id} is now {task.State}.");
    }

    private void DeleteTask()
    {
        TaskItem task = AskForTask();
        if (_reader.Confirm("Delete this task for good?"))
        {
            _tasks.DeleteTask(task.Id);
            _output.WriteLine("Deleted.");
        }
        else
        {
            _output.WriteLine("Kept.");
        }
    }

    private void FindById() => AskForTask();

    private void SearchText() => Show(_tasks.SearchText(_reader.ReadText("Search for")));

    private void SortTasks() => Show(_tasks.GetSorted(AskForSortOrder()));

    private void ShowDeadlines()
    {
        _output.WriteLine("Overdue:");
        Show(_tasks.GetOverdue());
        _output.WriteLine();
        _output.WriteLine($"Due in the next {ReportService.UpcomingDays} days:");
        Show(_tasks.GetUpcoming(ReportService.UpcomingDays));
    }

    private void ExportReport()
    {
        IReportFormatter[] formatters = [new TextReportFormatter(), new CsvReportFormatter()];
        for (int i = 0; i < formatters.Length; i++)
            _output.WriteLine($"{i + 1}. {formatters[i].FileExtension.ToUpperInvariant()}");

        string path = _reports.Export(formatters[_reader.ReadNumber("Format", 1, formatters.Length) - 1]);
        _log.Info($"Exported {Path.GetFileName(path)}");
        _output.WriteLine($"Report saved to {path}");
    }

    /// <summary>Counts the comparisons each method makes on the user's own tasks.</summary>
    private void CompareSorts()
    {
        List<TaskItem> tasks = _tasks.GetAll();
        ITaskSortStrategy order = AskForSortOrder();
        var merge = new CountingComparer<TaskItem>(order);
        var insertion = new CountingComparer<TaskItem>(order);
        var builtIn = new CountingComparer<TaskItem>(order);

        SortAlgorithms.MergeSort(tasks, merge);
        SortAlgorithms.InsertionSort(tasks, insertion);
        new List<TaskItem>(tasks).Sort(builtIn);

        _output.WriteLine($"Comparisons needed to sort {tasks.Count} tasks:");
        _output.WriteLine($"  Merge sort (hand-written):     {merge.Count}");
        _output.WriteLine($"  Insertion sort (hand-written): {insertion.Count}");
        _output.WriteLine($"  Built-in List.Sort:            {builtIn.Count}");
    }

    private ITaskSortStrategy AskForSortOrder()
    {
        ITaskSortStrategy[] orders = [new DueDateSort(), new PrioritySort(), new UrgencySort(_tasks.Today)];
        for (int i = 0; i < orders.Length; i++)
            _output.WriteLine($"{i + 1}. {orders[i].Name}");
        return orders[_reader.ReadNumber("Order", 1, orders.Length) - 1];
    }

    /// <summary>Asks for an ID, then finds and shows that task.</summary>
    private TaskItem AskForTask()
    {
        TaskItem task = _tasks.GetById(_reader.ReadNumber("Task ID", 1));
        Show([task]);
        return task;
    }

    private void Show(IReadOnlyList<TaskItem> tasks) => _table.Print(tasks, _tasks.Today);
}
