using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.Services;

// Load the saved tasks
List<TaskItem> tasks = new FileStorage("tasks.json").Load();

Console.WriteLine("Sorted by date:");
foreach (TaskItem task in new DateSort().Sort(tasks))
    Console.WriteLine(task.GetDetails());

Console.WriteLine("\nSorted by priority:");
foreach (TaskItem task in new PrioritySort().Sort(tasks))
    Console.WriteLine(task.GetDetails());

// Try both kinds of search
TaskSearch search = new TaskSearch();

Console.WriteLine("\nID 2: " + search.ById(tasks, 2)?.GetDetails());
Console.WriteLine("Name 'sita': " + search.ByName(tasks, "sita").Count + " found");

Console.ReadKey();