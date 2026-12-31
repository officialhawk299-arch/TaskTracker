namespace TaskTracker.Models;

/// <summary>Anything that has a unique ID, so it can be kept in a repository.</summary>
public interface IIdentifiable
{
    int Id { get; }
}
