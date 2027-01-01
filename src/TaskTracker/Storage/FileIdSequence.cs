using TaskTracker.Exceptions;

namespace TaskTracker.Storage;

/// <summary>Keeps the last used ID in a small text file, so it is remembered after a restart.</summary>
public class FileIdSequence(string filePath) : IIdSequence
{
    public int Next(int highestInUse) => Math.Max(ReadLastUsed(), highestInUse) + 1;

    public void MarkUsed(int id)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);
            File.WriteAllText(filePath, id.ToString());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not save the last used ID: {ex.Message}", ex);
        }
    }

    /// <summary>If the file is missing or damaged, 0 is safe because Next also checks the tasks.</summary>
    private int ReadLastUsed()
    {
        try
        {
            return File.Exists(filePath) && int.TryParse(File.ReadAllText(filePath), out int id) ? id : 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not read the last used ID: {ex.Message}", ex);
        }
    }
}
