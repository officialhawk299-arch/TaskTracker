using TaskTracker.Exceptions;
using TaskTracker.Models;

namespace TaskTracker.Storage;

/// <summary>
/// Keeps records in a SortedDictionary. IDs cannot repeat, and records always come back in
/// ID order, which binary search depends on.
/// </summary>
public class InMemoryRepository<T> : IRepository<T> where T : class, IIdentifiable
{
    private readonly SortedDictionary<int, T> _items = [];

    public int Count => _items.Count;

    public void Add(T item)
    {
        if (!_items.TryAdd(item.Id, item))
            throw new DuplicateIdException(item.Id);
    }

    public bool Remove(int id) => _items.Remove(id);

    public T? Find(int id) => _items.GetValueOrDefault(id);

    // A new list, so callers cannot change the repository by accident.
    public List<T> GetAll() => [.. _items.Values];
}
