using TaskTracker.Algorithms;
using TaskTracker.Models;
using TaskTracker.Sorting;

namespace TaskTracker.Tests;

[TestClass]
public class AlgorithmTests
{
    private static readonly DateOnly Today = new(2027, 1, 10);

    private static readonly List<TaskItem> Tasks =
    [
        new GeneralTask(1, "A", "P", "Sam", Today.AddDays(9), TaskPriority.Low),
        new BugTask(2, "B", "P", "Sam", Today.AddDays(2), TaskPriority.High, BugSeverity.Blocker),
        new GeneralTask(4, "C", "P", "Sam", Today.AddDays(5), TaskPriority.Critical),
        new GeneralTask(7, "D", "P", "Sam", Today.AddDays(2), TaskPriority.Low),
        new GeneralTask(9, "E", "P", "Sam", Today.AddDays(-1), TaskPriority.High)
    ];

    private static int[] SortedIds(ITaskSortStrategy strategy) =>
        [.. SortAlgorithms.MergeSort(Tasks, strategy).Select(t => t.Id)];

    [TestMethod]
    public void SortByDueDate_IsEarliestFirstAndStable()
    {
        // Tasks 2 and 7 share a due date, so they must keep their original order.
        CollectionAssert.AreEqual(new[] { 9, 2, 7, 4, 1 }, SortedIds(new DueDateSort()));
    }

    [TestMethod]
    public void SortByPriority_IsHighestFirstThenByDueDate()
    {
        CollectionAssert.AreEqual(new[] { 4, 9, 2, 7, 1 }, SortedIds(new PrioritySort()));
    }

    [TestMethod]
    public void SortByUrgency_UsesEachTasksOwnScore()
    {
        // Scores: 2 = 30+15+15, 9 = 30+30, 4 = 40, 7 = 10+15, 1 = 10. Tasks 2 and 9 tie on 60.
        CollectionAssert.AreEqual(new[] { 2, 9, 4, 7, 1 }, SortedIds(new UrgencySort(Today)));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(501)]
    public void HandWrittenSorts_MatchBuiltInSort(int count)
    {
        var random = new Random(42);
        List<int> numbers = [.. Enumerable.Range(0, count).Select(_ => random.Next(100))];
        List<int> expected = [.. numbers.Order()];

        CollectionAssert.AreEqual(expected, SortAlgorithms.MergeSort(numbers, Comparer<int>.Default));
        CollectionAssert.AreEqual(expected, SortAlgorithms.InsertionSort(numbers, Comparer<int>.Default));
    }

    [TestMethod]
    public void BinarySearch_FindsEveryIdAndNothingElse()
    {
        foreach (TaskItem task in Tasks)
            Assert.AreSame(task, SearchAlgorithms.BinarySearchById(Tasks, task.Id));
        foreach (int missing in new[] { 0, 3, 5, 10 })
            Assert.IsNull(SearchAlgorithms.BinarySearchById(Tasks, missing));
        Assert.IsNull(SearchAlgorithms.BinarySearchById(new List<TaskItem>(), 1));
    }

    [TestMethod]
    public void LinearSearch_ReturnsAllMatchesInOrder()
    {
        var low = SearchAlgorithms.LinearSearch(Tasks, t => t.Priority == TaskPriority.Low);
        CollectionAssert.AreEqual(new[] { 1, 7 }, low.Select(t => t.Id).ToArray());
    }
}
