# How to investigate the JSON bug in Visual Studio

These steps show how the bug was investigated on 1 January 2027. The screenshots are in `docs/evidence`.

1. Commit any changes of your own first.
2. In Visual Studio, open **View > Terminal** and go to the failing version: `git switch --detach 068714f`
3. Open `src/TaskTracker/Storage/JsonFileStore.cs`. In `Save`, click the left margin beside the `File.WriteAllText` line to set a breakpoint.
4. Open **Test > Test Explorer**. Right-click `SaveThenLoad_KeepsTypesAndValues` and choose **Debug**.
5. When it stops, open **Debug > Windows > Watch > Watch 1** and add `items` and `filePath`.
6. Press **F10** to run the line. It jumps to the `catch` line, because saving threw an error. Add `ex.Message` to Watch 1 to read it. Open **Debug > Windows > Call Stack**.
7. Read the message, then compare `Kind` in `TaskItem.cs` and `GeneralTask.cs`. Which one has `[JsonIgnore]`?
8. Stop debugging and return to the finished version: `git switch main`
9. Run the test again and check that it passes.
