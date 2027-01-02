using TaskTracker.Exceptions;
using TaskTracker.Factories;
using TaskTracker.Logging;
using TaskTracker.Models;
using TaskTracker.Reports;
using TaskTracker.Services;
using TaskTracker.Storage;
using TaskTracker.UI;

namespace TaskTracker;

/// <summary>Creates the parts of the program, connects them, and starts the menu.</summary>
public static class TrackerApp
{
    /// <returns>0 if the program ran normally, or 1 if it had to close because of an error.</returns>
    public static int Run(string dataFolder, TextReader input, TextWriter output)
    {
        var log = new TextFileLog(Path.Combine(dataFolder, "activity-log.txt"));
        var service = new TaskService(
            new InMemoryRepository<TaskItem>(),
            new JsonFileStore<TaskItem>(Path.Combine(dataFolder, "tasks.json")),
            new FileIdSequence(Path.Combine(dataFolder, "last-id.txt")),
            new TaskItemFactory(),
            TimeProvider.System);
        service.Subscribe(new ActivityLogObserver(log));

        try
        {
            service.Load();
            log.Info($"Program started with {service.GetAll().Count} tasks");
        }
        catch (DataFileException ex)
        {
            log.Error(ex.Message);
            output.WriteLine($"Problem: {ex.Message}");
            if (ex.BackupName is null)
            {
                output.WriteLine("The program will close so that your saved tasks are not overwritten.");
                return 1;
            }
            output.WriteLine("Starting with an empty task list.");
        }

        try
        {
            new ConsoleMenu(service, new ReportService(service, dataFolder), log, input, output).Run();
        }
        catch (Exception ex)
        {
            // Last resort: the menu already handles the errors it expects. Anything else is a fault
            // in the program, so record it and close with a clear message instead of crashing.
            log.Error($"Unexpected {ex.GetType().Name}: {ex.Message}");
            output.WriteLine("Something unexpected went wrong, so the program will close.");
            output.WriteLine("Every change that was saved is safe. The details are in activity-log.txt.");
            return 1;
        }
        log.Info("Program closed");
        return 0;
    }
}
