using TaskTracker.Models;

namespace TaskTracker.Services;

// Shows high priority tasks first, using C#'s built-in sorting
public class PrioritySort : ITaskSort
{
    public List<TaskItem> Sort(List<TaskItem> tasks)
    {
        return tasks.OrderByDescending(task => task.Priority).ToList();
    }
}