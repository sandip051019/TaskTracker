using TaskTracker.Data;
using TaskTracker.Models;

FileStorage storage = new FileStorage("tasks.json");

try
{
    List<TaskItem> tasks = storage.Load();
    Console.WriteLine($"Loaded {tasks.Count} tasks.");

    if (tasks.Count == 0)
    {
        tasks.Add(new FeatureTask { Id = 1, Title = "Add menu", AssignedTo = "Sita", DueDate = DateTime.Today.AddDays(3), Points = 5 });
        tasks.Add(new BugTask { Id = 2, Title = "Fix login", AssignedTo = "Ram", DueDate = DateTime.Today.AddDays(-1), BugSteps = "Enter empty password" });
        storage.Save(tasks);
        Console.WriteLine("Saved 2 test tasks.");
    }

    foreach (TaskItem task in tasks)
    {
        Console.WriteLine(task.GetDetails());
    }
}
catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
{
    Console.WriteLine(ex.Message);
}


Console.WriteLine("Press any key to exit...");
Console.ReadKey();