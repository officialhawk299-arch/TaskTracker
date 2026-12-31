namespace TaskTracker.Services;

/// <summary>
/// Observer pattern: anything that wants to be told when tasks change. The service does not
/// need to know what each observer does with the news.
/// </summary>
public interface ITaskObserver
{
    void OnTaskChanged(string description);
}
