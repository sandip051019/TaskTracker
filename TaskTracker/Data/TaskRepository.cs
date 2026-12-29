using TaskTracker.Models;

namespace TaskTracker.Data;

public class TaskRepository : ITaskRepository
{
    private List<TaskItem> tasks = new List<TaskItem>();

    public void Add(TaskItem task)
    {
        foreach (TaskItem item in tasks)
        {
            if (item.Id == task.Id)
            {
                throw new InvalidOperationException("This ID already exists.");
            }
        }
        tasks.Add(task);
    }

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

    public void Update(int id, string title, string assignedTo, DateTime dueDate, Priority priority)
    {
        TaskItem task = FindById(id);
        task.Title = title;
        task.AssignedTo = assignedTo;
        task.DueDate = dueDate;
        task.Priority = priority;
    }

    public void UpdateStatus(int id, Status status)
    {
        TaskItem task = FindById(id);
        task.Status = status;
    }

    public List<TaskItem> GetAll()
    {
        return tasks;
    }
}