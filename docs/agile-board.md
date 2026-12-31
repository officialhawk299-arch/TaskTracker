# Agile board content

Copy these cards to your own Trello board. The status shown is the real status on 31 December 2026.

- **Use the real dates.** All the "Done" cards were built with Claude in one session on 31 December 2026. Don't spread them over earlier dates.
- **Keep it up to date.** Move a card when you really start or finish it, and take a screenshot each time.

Suggested lists: **Backlog, To do, Doing, Done**

## Sprint 1: build the program (31 December 2026) - Done

| Card | User story | Acceptance criteria | Commit |
|---|---|---|---|
| Task types | As a team member, I want different kinds of task so that each holds the right details. | General, bug and feature tasks exist; empty titles are rejected; a task must be started before it is done | `c915fe3` `bce69d7` |
| Save and load | As a user, I want my tasks saved so that nothing is lost when I close the program. | Tasks return after a restart; a missing file gives an empty list; a damaged file is backed up | `82cf0a4` |
| Bug: JSON tests fail | As a user, I want tasks to load correctly so that I can trust the program. | The save and load tests pass | `ae1956b` |
| Activity log | As a manager, I want a log so that I can see what changed. | Each change adds a dated line; a log problem does not stop the program | `3dc136a` |
| Search and sort | As a user, I want to find and order tasks so that I know what to do next. | Find by ID; search text; sort by date, priority and urgency; results match the built-in sort | `685413a` |
| Manage tasks | As a user, I want to add, edit, move and delete tasks so that the list stays correct. | Every change is saved and logged; an unknown ID gives a clear message | `be0c965` |
| Reports | As a manager, I want overdue and upcoming reports so that I can act early. | Lists overdue tasks and those due within 7 days; exports TXT and CSV | `9d46363` |
| Console menu | As a user, I want a simple menu so that I can use every feature. | Invalid input is asked for again; "cancel" goes back | `d27093e` |
| Failure tests | As a user, I want file problems handled so that my data is safe. | Damaged, locked and unsaveable files are tested | `4148545` |
| UML diagrams | As a marker, I want diagrams that match the code so that I can follow the design. | Class and sequence diagrams match the code | `b81de0d` |

## Sprint 2: check it and collect evidence - To do

| Card | Done when |
|---|---|
| Open and run the solution in Visual Studio 2026 | It builds, runs and passes every test there |
| Learn the code | I can explain each folder and pattern without notes |
| Debug a bug in Visual Studio | I have breakpoint, watch and call stack screenshots |
| Put the project on GitHub | The repository, commits and README are visible |
| Finish the design document | Every [ADD] and [WRITE] marker is replaced |
| Record the screencast | It is under 10 minutes and covers Task 4 |

## Backlog: real improvements still to make

These are real gaps, and good ones to code yourself in Visual Studio. Each gives you a genuine commit and board update.

| Card | User story | Acceptance criteria |
|---|---|---|
| Check title length early | As a user, I want to know at once if a title is too long so that I don't lose the form. | A title over 80 characters is asked for again straight away; a test covers it |
| Never reuse an ID | As a manager, I want IDs to stay unique so that the log is never confusing. | After deleting the newest task, the next task gets a new number, even after a restart |
| Filter by status | As a user, I want to list only tasks in one status so that long lists are easier to read. | The menu offers a status and shows only matching tasks |
