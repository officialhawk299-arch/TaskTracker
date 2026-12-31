using TaskTracker.Models;

namespace TaskTracker.Algorithms;

/// <summary>Searching written by hand.</summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Binary search by ID. The list must already be in ID order. Each step halves the
    /// part left to search, so it is O(log n).
    /// </summary>
    /// <returns>The matching item, or null if there is none.</returns>
    public static T? BinarySearchById<T>(IReadOnlyList<T> sortedById, int id) where T : class, IIdentifiable
    {
        int low = 0;
        int high = sortedById.Count - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            T candidate = sortedById[middle];
            if (candidate.Id == id)
                return candidate;
            if (candidate.Id < id)
                low = middle + 1;
            else
                high = middle - 1;
        }
        return null;
    }

    /// <summary>Linear search: checks every item, so it works on unsorted data. O(n).</summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> items, Predicate<T> matches)
    {
        var found = new List<T>();
        foreach (T item in items)
        {
            if (matches(item))
                found.Add(item);
        }
        return found;
    }
}
