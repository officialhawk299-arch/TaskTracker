namespace TaskTracker.Algorithms;

/// <summary>
/// Sorting written by hand. Both methods return a new list and are stable, meaning that
/// items which compare as equal stay in their original order.
/// </summary>
public static class SortAlgorithms
{
    /// <summary>
    /// Merge sort: split the list in half, sort each half, then merge them. O(n log n).
    /// </summary>
    public static List<T> MergeSort<T>(IReadOnlyList<T> items, IComparer<T> comparer)
    {
        if (items.Count <= 1)
            return [.. items];

        int middle = items.Count / 2;
        List<T> left = MergeSort([.. items.Take(middle)], comparer);
        List<T> right = MergeSort([.. items.Skip(middle)], comparer);
        return Merge(left, right, comparer);
    }

    /// <summary>
    /// Insertion sort: take each item in turn and slide it back into place. O(n²), so it is
    /// only here to compare with merge sort.
    /// </summary>
    public static List<T> InsertionSort<T>(IReadOnlyList<T> items, IComparer<T> comparer)
    {
        List<T> sorted = [.. items];
        for (int i = 1; i < sorted.Count; i++)
        {
            T current = sorted[i];
            int position = i;
            while (position > 0 && comparer.Compare(sorted[position - 1], current) > 0)
            {
                sorted[position] = sorted[position - 1];
                position--;
            }
            sorted[position] = current;
        }
        return sorted;
    }

    private static List<T> Merge<T>(List<T> left, List<T> right, IComparer<T> comparer)
    {
        var merged = new List<T>(left.Count + right.Count);
        int l = 0, r = 0;
        while (l < left.Count && r < right.Count)
        {
            // On a tie the left item goes first, which keeps the sort stable.
            if (comparer.Compare(left[l], right[r]) <= 0)
                merged.Add(left[l++]);
            else
                merged.Add(right[r++]);
        }
        merged.AddRange(left.Skip(l));
        merged.AddRange(right.Skip(r));
        return merged;
    }
}
