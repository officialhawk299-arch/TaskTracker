using TaskTracker.Models;

namespace TaskTracker.UI;

/// <summary>Prints tasks as a table.</summary>
public class TaskTablePrinter(TextWriter output)
{
    public void Print(IReadOnlyList<TaskItem> tasks, DateOnly today)
    {
        if (tasks.Count == 0)
        {
            output.WriteLine("No tasks to show.");
            return;
        }

        output.WriteLine($"{"ID",-4} {"Title",-28} {"Project",-14} {"Assignee",-10} {"Due",-10} " +
            $"{"Priority",-8} {"Status",-10} {"Score",5}  Details");
        foreach (TaskItem task in tasks)
        {
            string overdue = task.IsOverdue(today) ? "  ** OVERDUE **" : "";
            output.WriteLine($"{task.Id,-4} {Shorten(task.Title, 28),-28} {Shorten(task.Project, 14),-14} " +
                $"{Shorten(task.Assignee, 10),-10} {task.DueDate:yyyy-MM-dd} {task.Priority,-8} {task.State,-10} " +
                $"{task.GetUrgency(today),5}  {task.Kind}, {task.DescribeExtra()}{overdue}");
        }
    }

    private static string Shorten(string text, int length) =>
        text.Length <= length ? text : text[..(length - 3)] + "...";
}
