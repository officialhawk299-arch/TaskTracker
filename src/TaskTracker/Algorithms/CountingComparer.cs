namespace TaskTracker.Algorithms;

/// <summary>Wraps another comparer and counts how often it is used, to compare sorting methods fairly.</summary>
public class CountingComparer<T>(IComparer<T> inner) : IComparer<T>
{
    public int Count { get; private set; }

    public int Compare(T? x, T? y)
    {
        Count++;
        return inner.Compare(x, y);
    }
}
