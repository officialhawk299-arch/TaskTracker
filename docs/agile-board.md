# Agile board content

These cards are on the [Trello board](https://trello.com/b/piFjr7c3/cet2007-task-tracker), which was set up on 1 January 2027. The status shown is the real status on 2 January 2027.


Lists: **Backlog, To Do, Doing, Done**

## Sprint 1: build the program (31 December 2026) - Done

| Card | User story | Acceptance criteria | Commit |
|---|---|---|---|
| Task types | As a team member, I want different kinds of task so that each holds the right details. | General, bug and feature tasks exist; empty titles are rejected; a task must be started before it is done | `a6e699d` `51a9b94` |
| Save and load | As a user, I want my tasks saved so that nothing is lost when I close the program. | Tasks return after a restart; a missing file gives an empty list; a damaged file is backed up | `068714f` |
| Bug: JSON tests fail | As a user, I want tasks to load correctly so that I can trust the program. | The save and load tests pass | `f13f965` |
| Activity log | As a manager, I want a log so that I can see what changed. | Each change adds a dated line; a log problem does not stop the program | `1b838e3` |
| Search and sort | As a user, I want to find and order tasks so that I know what to do next. | Find by ID; search text; sort by date, priority and urgency; results match the built-in sort | `905d1d5` |
| Manage tasks | As a user, I want to add, edit, move and delete tasks so that the list stays correct. | Every change is saved and logged; an unknown ID gives a clear message | `9a4c308` |
| Reports | As a manager, I want overdue and upcoming reports so that I can act early. | Lists overdue tasks and those due within 7 days; exports TXT and CSV | `8fbdf57` |
| Console menu | As a user, I want a simple menu so that I can use every feature. | Invalid input is asked for again; "cancel" goes back | `174fb47` |
| Failure tests | As a user, I want file problems handled so that my data is safe. | Damaged, locked and unsaveable files are tested | `8230212` |
| UML diagrams | As a marker, I want diagrams that match the code so that I can follow the design. | Class and sequence diagrams match the code | `e438e98` |

## Sprint 2: improve it and collect evidence (started 1 January 2027)

| Card | User story or "done when" | Acceptance criteria | Status |
|---|---|---|---|
| Open and run in Visual Studio 2026 | It builds, runs and passes every test there | 48 of 48 tests pass | Done 1 January |
| Check title length early | As a user, I want to know at once if a title is too long so that I don't lose the form. | A title over 80 characters is asked for again straight away; a test covers it | Done 1 January, `ae35ef1` |
| Never reuse an ID | As a manager, I want IDs to stay unique so that the log is never confusing. | After deleting the newest task, the next task gets a new number, even after a restart | Done 1 January, `140a7f9` |
| Filter by status | As a user, I want to list only tasks in one status so that long lists are easier to read. | The menu offers a status and shows only matching tasks | Done 1 January, `a32ad5c` |
| Detailed edit log | As a manager, I want to see what changed in an edit so that I can trace mistakes. | Each edit records the old and new value of every field that changed; a test covers it | Done 2 January, `3178b4c` |
| Handle unexpected errors | As a user, I want a clear message if something goes wrong so that I know my saved tasks are safe. | The error is logged and the program closes with a message; a test covers it | Done 2 January, `690e525` |
| Test every menu option | As a developer, I want each option tested so that a change cannot break one unnoticed. | Every menu option is used in a test; 61 of 61 tests pass | Done 2 January, `1308a6d` |
| Learn the code | I can explain each folder and pattern without notes | I can answer the practice questions in the walkthrough | To do |
| Debug a bug in Visual Studio | I have breakpoint, watch and call stack screenshots | The reflection is in my own words | Doing: screenshots taken 1 January, reflection drafted 2 January |
| Put the project on GitHub | The repository, commits and README are visible | https://github.com/officialhawk299-arch/TaskTracker | Done, 1 Jan 2027 |
| Finish the design document | Every section is complete | | Doing |
| Record the screencast | It is under 10 minutes and covers Task 4 | | To do |

## Backlog: real improvements still to make

| Card | User story | Acceptance criteria |
|---|---|---|
| Fit the table in a narrow window | As a user, I want each task on one line so that the list is easy to read. | No row wraps in the default Visual Studio console window |
| Edit bug severity and feature hours | As a user, I want to correct these details so that I don't have to delete the task and add it again. | The edit form asks for them, for the right kind of task only |
