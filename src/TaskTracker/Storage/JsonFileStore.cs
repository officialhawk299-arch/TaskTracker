using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Exceptions;
using TaskTracker.Models;

namespace TaskTracker.Storage;

/// <summary>Stores records in a JSON file.</summary>
public class JsonFileStore<T>(string filePath) : IDataStore<T> where T : IIdentifiable
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        // Report missing values as errors instead of quietly filling in defaults.
        RespectRequiredConstructorParameters = true
    };

    /// <summary>
    /// Loads every record. A missing file means a first run, so the list is empty. A damaged
    /// file is copied to a backup before the error is reported, so no data is lost.
    /// </summary>
    public List<T> Load()
    {
        if (!File.Exists(filePath))
            return [];

        try
        {
            string json = File.ReadAllText(filePath);
            List<T?> items = JsonSerializer.Deserialize<List<T?>>(json, Options)
                ?? throw new JsonException("The file does not contain a list.");
            if (items.Contains(default))
                throw new JsonException("The list contains an empty record.");
            if (items.DistinctBy(item => item!.Id).Count() != items.Count)
                throw new JsonException("Two records have the same ID.");
            return items!;
        }
        // NotSupportedException: a record has no "kind". TrackerException: a value breaks a task rule.
        catch (Exception ex) when (ex is JsonException or NotSupportedException or TrackerException)
        {
            string backup = BackUpDamagedFile();
            throw new DataFileException(
                $"{Path.GetFileName(filePath)} is damaged and could not be read. A copy was kept as {backup}.", ex, backup);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not open {filePath}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Writes to a temporary file first and then swaps it in, so a crash part way through
    /// cannot leave a half-written data file.
    /// </summary>
    public void Save(IReadOnlyCollection<T> items)
    {
        string tempPath = filePath + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);
            File.WriteAllText(tempPath, JsonSerializer.Serialize(items, Options));
            File.Move(tempPath, filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not save {filePath}: {ex.Message}", ex);
        }
    }

    private string BackUpDamagedFile()
    {
        string backupPath = $"{filePath}.corrupt-{DateTime.Now:yyyyMMdd-HHmmss-fff}";
        try
        {
            File.Copy(filePath, backupPath);
            return Path.GetFileName(backupPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"{filePath} is damaged and could not be backed up: {ex.Message}", ex);
        }
    }
}
