using TaskTracker.Models;

namespace TaskTracker.Services;

public class TaskSearch
{
    // Finds a task by ID. Checks the middle, then drops the half that can't have it
    public TaskItem? ById(List<TaskItem> tasks, int id)
    {
        // This only works if the list is in ID order
        List<TaskItem> sorted = tasks.OrderBy(task => task.Id).ToList();
        int low = 0;
        int high = sorted.Count - 1;

        while (low <= high)
        {
            int middle = (low + high) / 2;

            if (sorted[middle].Id == id) return sorted[middle];
            if (sorted[middle].Id < id) low = middle + 1;
            else high = middle - 1;
        }
        return null;
    }

    // Finds tasks by person, ignoring capital letters
    public List<TaskItem> ByName(List<TaskItem> tasks, string name)
    {
        return tasks.Where(task => task.AssignedTo.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}