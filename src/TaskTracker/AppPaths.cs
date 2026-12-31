namespace TaskTracker;

/// <summary>Decides where the data files live.</summary>
public static class AppPaths
{
    /// <summary>
    /// The Data folder next to TaskTracker.sln, so the files are easy to find when running from
    /// Visual Studio. If there is no solution file, it is a Data folder beside the program.
    /// </summary>
    public static string FindDataFolder()
    {
        for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "TaskTracker.sln")))
                return Path.Combine(folder.FullName, "Data");
        }
        return Path.Combine(AppContext.BaseDirectory, "Data");
    }
}
