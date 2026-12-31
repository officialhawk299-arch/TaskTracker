using TaskTracker.Logging;

namespace TaskTracker.Services;

/// <summary>Writes every task change to the activity log.</summary>
public class ActivityLogObserver(IActivityLog log) : ITaskObserver
{
    public void OnTaskChanged(string description) => log.Info(description);
}
