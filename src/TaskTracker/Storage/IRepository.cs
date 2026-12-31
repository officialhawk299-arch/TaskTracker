using TaskTracker.Models;

namespace TaskTracker.Storage;

/// <summary>A collection of records that each have a unique ID.</summary>
public interface IRepository<T> where T : IIdentifiable
{
    int Count { get; }
    void Add(T item);
    bool Remove(int id);
    T? Find(int id);

    /// <summary>All records, in ID order.</summary>
    List<T> GetAll();
}
