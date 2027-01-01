# How to investigate the JSON bug in Visual Studio

This lets you see the real bug for yourself and take real screenshots. Your reflection should say that you went back to the failing version to investigate it.

1. Commit any changes of your own first.
2. In Visual Studio, open **View > Terminal** and go to the failing version: `git switch --detach 403b2c6`
3. Open `src/TaskTracker/Storage/JsonFileStore.cs`. In `Save`, click the left margin beside the `File.WriteAllText` line to set a breakpoint.
4. Open **Test > Test Explorer**. Right-click `SaveThenLoad_KeepsTypesAndValues` and choose **Debug**.
5. When it stops, open **Debug > Windows > Watch > Watch 1** and add `items` and `filePath`. **Take a screenshot.**
6. Press **F10** to run the line. The error appears. Open **Debug > Windows > Call Stack**. **Take a screenshot.**
7. Read the message, then compare `Kind` in `TaskItem.cs` and `GeneralTask.cs`. Which one has `[JsonIgnore]`?
8. Stop debugging and return to the finished version: `git switch main`
9. Run the test again and check that it passes.
