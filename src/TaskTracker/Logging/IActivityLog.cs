namespace TaskTracker.Logging;

/// <summary>Records what the program does.</summary>
public interface IActivityLog
{
    /// <summary>Why the last write failed, or null if it worked.</summary>
    string? LastError { get; }

    void Info(string message);
    void Error(string message);
}
