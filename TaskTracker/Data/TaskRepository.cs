using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Data;

public class TaskRepository : ITaskRepository
{
    // List to store all the tasks.
    private List<TaskItem> tasks = new List<TaskItem>();

    // Adds a new task to the list.
    public void Add(TaskItem task)
    {
        foreach (TaskItem item in tasks)
        {
            // Checking if the task ID already exists.
            if (item.Id == task.Id)
            {
                throw new InvalidOperationException("This ID already exists.");
            }
        }
        tasks.Add(task);
        Logger.Instance.Log($"Task {task.Id} added.");
    }

    // Finds a task using its ID.
    public TaskItem FindById(int id)
    {
        foreach (TaskItem item in tasks)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        throw new KeyNotFoundException("Task not found.");
    }

    // Updates the details of an existing task.
    public void Update(int id, string title, string assignedTo, DateTime dueDate, Priority priority)
    {
        TaskItem task = FindById(id);
        task.Title = title;
        task.AssignedTo = assignedTo;
        task.DueDate = dueDate;
        task.Priority = priority;
        Logger.Instance.Log($"Task {id} updated.");
    }

    // Changes the status of a task.
    public void UpdateStatus(int id, Status status)
    {
        TaskItem task = FindById(id);
        task.Status = status;
        Logger.Instance.Log($"Task {id} status changed to {status}.");
    }

    // Removes a task using its ID.
    public void Delete(int id)
    {
        tasks.Remove(FindById(id));
        Logger.Instance.Log($"Task {id} deleted.");
    }

    // Returns the complete list of tasks.
    public List<TaskItem> GetAll()
    {
        return tasks;
    }
}