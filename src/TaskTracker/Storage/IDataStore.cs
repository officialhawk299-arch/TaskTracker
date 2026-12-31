namespace TaskTracker.Storage;

/// <summary>Saves records somewhere permanent and loads them back.</summary>
public interface IDataStore<T>
{
    List<T> Load();
    void Save(IReadOnlyCollection<T> items);
}
