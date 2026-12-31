namespace TaskTracker.Logging;

/// <summary>Adds dated lines to a TXT file.</summary>
public class TextFileLog(string filePath) : IActivityLog
{
    public string? LastError { get; private set; }

    public void Info(string message) => Write("INFO", message);

    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        // Keep each entry on one line, even if the message contains line breaks.
        string oneLine = message.ReplaceLineEndings(" ");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);
            File.AppendAllText(filePath,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {oneLine}{Environment.NewLine}");
            LastError = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem should not stop the user's work, so the menu shows a warning instead.
            LastError = ex.Message;
        }
    }
}
