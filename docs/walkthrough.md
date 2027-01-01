# Code walkthrough

Read this beside the code. Each part says what to look at and how to explain it.

## What happens when you add a task

1. `Program.cs` starts `TrackerApp.Run`, which creates the parts and connects them.
2. `ConsoleMenu.AddTask` asks the questions through `InputReader`, which repeats a question until the answer is valid.
3. `TaskService.AddTask` gets the next ID from `FileIdSequence`, which remembers the last ID used, and asks `TaskItemFactory` for the right kind of task.
4. The `TaskItem` constructor checks the rules. A broken rule throws `InvalidTaskException`.
5. The service puts the task in the repository, saves everything to JSON, then tells its observers.
6. `ActivityLogObserver` writes the line in the log.

The sequence diagram shows the same steps.

## Object-oriented ideas

| Idea | Where | How to explain it |
|---|---|---|
| Encapsulation | `TaskItem` | The setters are private, so other code cannot put a task into an invalid state. |
| Inheritance | `BugTask`, `FeatureTask`, `GeneralTask` | They share everything in `TaskItem` and add only what is different. |
| Polymorphism | `ExtraUrgency`, `DescribeExtra` | `UrgencySort` calls `GetUrgency` on any task, and each kind adds its own part. No `if (task is BugTask)` is needed. |
| Interfaces | `IDataStore<T>`, `ITaskObserver` | The service depends on what a part does, not how. The tests use a fake store, so they need no files. |
| Generics | `InMemoryRepository<T>`, `JsonFileStore<T>` | They work for anything with an ID, not only tasks. |

## Why these patterns

**Factory.** Three kinds of task need different values. Without the factory, the menu would have to know every subclass. A new kind mainly means a new class and one new line in the factory, although the menu must also ask for any new detail and `TaskItem` needs a JSON label for it.

**Strategy.** The program sorts the same tasks in three ways. Each way is a small class with a `Compare` method, and `MergeSort` accepts any of them. The alternative is a long `switch` inside the sorting code.

**Observer.** Changes must be logged, but saving tasks and writing logs are separate jobs. The service only announces a change. An email alert could be added later without editing `TaskService`.

## Searching and sorting

- **Binary search** (`GetById`) halves the list each time, so it needs IDs in order. `SortedDictionary` keeps them in order. The dictionary could look up an ID directly, and copying the list first takes O(n) time. Binary search is written by hand here to show the algorithm.
- **Linear search** (`SearchText`) checks every task, because matching text could be anywhere.
- **Merge sort** is O(n log n) and stable. **Insertion sort** is O(n²) at worst, but it can win on short or nearly sorted lists. Menu option 12 counts the comparisons on your own tasks.

## When things go wrong

| Problem | What the program does |
|---|---|
| Invalid input | Asks again |
| A broken task rule or unknown ID | Shows a message, logs it, returns to the menu |
| `tasks.json` missing | Starts with an empty list |
| `tasks.json` damaged | Makes a copy, then starts with an empty list |
| `tasks.json` cannot be opened | Closes, so the file is not overwritten |
| The log cannot be written | Shows a warning and carries on |

## Questions to practise

1. Why is `TaskItem` abstract?
2. What would you change to add a "Research" task?
3. Why does `UpdateDetails` check every value before changing any?
4. Why does `Save` write to a temporary file first?
5. Why must a list be in order for binary search?
