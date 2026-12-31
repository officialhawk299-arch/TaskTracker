# Task & Project Tracker

A C# console program that helps a small team keep track of its work. It was made for CET2007, Scenario 3.

## What it does

- Adds, edits, deletes and lists tasks. A task can be a general task, a bug or a feature.
- Moves tasks between to-do, in progress and done.
- Finds a task by ID, or searches by title, project or assignee.
- Sorts by due date, priority or urgency score.
- Shows overdue tasks and tasks due in the next 7 days, and exports them to TXT or CSV.
- Saves to JSON after every change and keeps a dated TXT log.

## How to run it

You need Visual Studio 2026 with the **.NET desktop development** workload (.NET 10).

1. Open `TaskTracker.sln`.
2. Right-click the **TaskTracker** project and choose **Set as Startup Project**.
3. Press **F5**.

To run the tests, choose **Test > Run All Tests**.

The program keeps its files in the `Data` folder next to the solution:

| File | Contents |
|---|---|
| `tasks.json` | Saved tasks. The repository includes four example tasks. |
| `activity-log.txt` | Dated record of changes and errors |
| `report-*.txt`, `report-*.csv` | Exported reports |

## How the code is organised

| Folder | Job |
|---|---|
| `Models` | The task classes and their rules |
| `Factories` | Creates the right kind of task |
| `Storage` | Keeps tasks in memory and saves them to JSON |
| `Algorithms`, `Sorting` | Hand-written searching and sorting, and the sort orders |
| `Services` | The main operations, used by the menu |
| `Reports` | Builds and formats reports |
| `Logging` | Writes the TXT log |
| `UI` | The menu, questions and table |
| `Exceptions` | Errors the program expects and can explain |

`Program.cs` only starts the program. `TrackerApp.cs` creates the parts and connects them.

## Design choices

- **Factory** (`TaskItemFactory`): one place decides whether to create a `GeneralTask`, `BugTask` or `FeatureTask`.
- **Strategy** (`ITaskSortStrategy`): each sort order is its own class, so the sorting code never changes when an order is added.
- **Observer** (`ITaskObserver`): `TaskService` announces changes and `ActivityLogObserver` logs them, so the service knows nothing about log files.
- **Merge sort** is the main sort because it is fast on long lists and keeps equal items in order. Insertion sort and the built-in sort are included for comparison.
- **Safe saving**: data goes to a temporary file that then replaces the real one. A damaged file is copied before the program starts with an empty list. If the file cannot be opened at all, the program closes instead of overwriting it.

The UML diagrams are in [docs/uml](docs/uml). The `.puml` files are the editable PlantUML source.

## Known limits

- One person uses it at a time; two copies running together would overwrite each other's changes.
- If the task with the highest ID is deleted, the next new task reuses that ID.
- A title that is too long is only rejected after the whole form is filled in.
- If a save fails, the change stays in memory until a later save works.

## Use of AI

The code, tests, diagrams and first drafts of the documents were written with Claude (Anthropic). Commits it wrote are marked `Co-Authored-By: Claude`.
