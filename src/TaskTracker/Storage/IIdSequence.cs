namespace TaskTracker.Storage;

/// <summary>Hands out IDs and remembers the last one used, so a deleted task's ID is never reused.</summary>
public interface IIdSequence
{
    /// <summary>The next free ID, which is always above the highest ID still in the list.</summary>
    int Next(int highestInUse);

    void MarkUsed(int id);
}
