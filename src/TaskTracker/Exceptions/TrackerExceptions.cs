namespace TaskTracker.Exceptions;

/// <summary>Base class for errors the program expects and can explain to the user.</summary>
public abstract class TrackerException : Exception
{
    protected TrackerException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>A value entered for a task breaks one of the rules, e.g. an empty title.</summary>
public class InvalidTaskException(string message) : TrackerException(message);

/// <summary>No task has the requested ID.</summary>
public class TaskNotFoundException(int id) : TrackerException($"There is no task with ID {id}.");

/// <summary>A record with the same ID is already stored.</summary>
public class DuplicateIdException(int id) : TrackerException($"ID {id} is already in use.");

/// <summary>A data file could not be read or written.</summary>
public class DataFileException(string message, Exception? inner = null, string? backupName = null)
    : TrackerException(message, inner)
{
    /// <summary>
    /// The copy made of a damaged file, or null if there is none. Without a copy it is not
    /// safe to carry on, because the next save would replace the original file.
    /// </summary>
    public string? BackupName { get; } = backupName;
}
