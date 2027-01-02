using System.Globalization;
using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.UI;

// Handles everything the user sees and types
public class Menu
{
    private TaskRepository repo = new TaskRepository();
    private FileStorage storage = new FileStorage("tasks.json");

    public void Run()
    {
        Load();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== TASK TRACKER =====");
            Console.WriteLine("1. View tasks\n2. Add task\n3. Update task\n4. Change status");
            Console.WriteLine("5. Delete task\n6. Search\n7. Sort\n8. Summary\n0. Exit");

            // Errors are caught here so the app doesn't crash
            try
            {
                switch (ReadNumber("Choose: ", 0, 8))
                {
                    case 1: Show(repo.GetAll()); break;
                    case 2: AddTask(); break;
                    case 3: UpdateTask(); break;
                    case 4: ChangeStatus(); break;
                    case 5: DeleteTask(); break;
                    case 6: Search(); break;
                    case 7: Sort(); break;
                    case 8: Summary(); break;
                    case 0: running = false; break;
                }
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException
                || ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine(ex.Message);
                Logger.Instance.Log($"Error: {ex.Message}");
            }
        }
    }

    private void Load()
    {
        try
        {
            repo.GetAll().AddRange(storage.Load());
        }
        catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void AddTask()
    {
        Console.WriteLine("What kind of task is this?");
      
        int type = ReadNumber("1. Feature  2. Bug  3. General: ", 1, 3);
        TaskItem task;

        if (type == 1)
            task = new FeatureTask { Points = ReadNumber("How big is it? (1-20): ", 1, 20) };
        else if (type == 2)
            task = new BugTask { BugSteps = ReadText("How do you make the bug happen?: ") };
        else
            task = new GeneralTask();
        // Next free ID, so there are no duplicates
        task.Id = repo.GetAll().Count == 0 ? 1 : repo.GetAll().Max(t => t.Id) + 1;
        task.Title = ReadText("Title: ");
        task.AssignedTo = ReadText("Assigned to: ");
        task.DueDate = ReadDate();
        task.Priority = ReadPriority();

        repo.Add(task);
        storage.Save(repo.GetAll());
        Console.WriteLine($"Task {task.Id} added.");
    }

    private void UpdateTask()
    {
        int id = ReadId();
        repo.FindById(id); // check it exists before asking more questions
        repo.Update(id, ReadText("New title: "), ReadText("Assigned to: "), ReadDate(), ReadPriority());
        storage.Save(repo.GetAll());
        Console.WriteLine("Task updated.");
    }

    private void ChangeStatus()
    {
        int id = ReadId();
        repo.FindById(id);
        int choice = ReadNumber("1. To do  2. In progress  3. Done: ", 1, 3);
        repo.UpdateStatus(id, (Status)(choice - 1));
        storage.Save(repo.GetAll());
        Console.WriteLine("Status changed.");
    }

    private void DeleteTask()
    {
        int id = ReadId();
        Console.WriteLine(repo.FindById(id).GetDetails());

        if (ReadText("Delete this task? (y/n): ").ToLower() == "y")
        {
            repo.Delete(id);
            storage.Save(repo.GetAll());
            Console.WriteLine("Task deleted.");
        }
    }

    private void Search()
    {
        TaskSearch search = new TaskSearch();

        if (ReadNumber("1. By ID  2. By name: ", 1, 2) == 1)
        {
            TaskItem? task = search.ById(repo.GetAll(), ReadId());
            Console.WriteLine(task == null ? "Task not found." : task.GetDetails());
        }
        else
        {
            Show(search.ByName(repo.GetAll(), ReadText("Name: ")));
        }
    }

    private void Sort()
    {
        int choice = ReadNumber("1. By due date  2. By priority: ", 1, 2);
        ITaskSort sorter = choice == 1 ? new DateSort() : new PrioritySort();
        Show(sorter.Sort(repo.GetAll()));
    }

    private void Summary()
    {
        List<TaskItem> tasks = repo.GetAll();
        Console.WriteLine($"To do: {tasks.Count(t => t.Status == Status.ToDo)}");
        Console.WriteLine($"In progress: {tasks.Count(t => t.Status == Status.InProgress)}");
        Console.WriteLine($"Done: {tasks.Count(t => t.Status == Status.Done)}");
        Console.WriteLine($"Overdue: {tasks.Count(t => t.IsOverdue())}");
    }

    // Shows tasks in columns, with overdue ones in red
    private void Show(List<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        Console.WriteLine($"\n{"ID",-4}{"Type",-9}{"Title",-20}{"Assigned",-12}{"Due date",-12}{"Priority",-10}Status");

        foreach (TaskItem task in tasks)
        {
            if (task.IsOverdue()) Console.ForegroundColor = ConsoleColor.Red;

            string type = task is BugTask ? "Bug" : task is FeatureTask ? "Feature" : "General";
            Console.WriteLine($"{task.Id,-4}{type,-9}{task.Title,-20}{task.AssignedTo,-12}{task.DueDate,-12:yyyy-MM-dd}{task.Priority,-10}{task.Status}");
            Console.ResetColor();
        }
    }

    // The methods below keep asking until the input is valid
    private string ReadText(string question)
    {
        while (true)
        {
            Console.Write(question);
            string text = (Console.ReadLine() ?? "").Trim();
            if (text != "") return text;
            Console.WriteLine("This cannot be empty.");
        }
    }

    private int ReadNumber(string question, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadText(question), out int number) && number >= min && number <= max)
                return number;
            Console.WriteLine($"Enter a number from {min} to {max}.");
        }
    }

    private int ReadId()
    {
        return ReadNumber("Task ID: ", 1, int.MaxValue);
    }

    private DateTime ReadDate()
    {
        while (true)
        {
            string text = ReadText("Due date (yyyy-mm-dd): ");
            if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                return date;
            Console.WriteLine("Wrong date format.");
        }
    }

    private Priority ReadPriority()
    {
        return (Priority)(ReadNumber("Priority 1. Low  2. Medium  3. High: ", 1, 3) - 1);
    }
}