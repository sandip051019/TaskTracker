using TaskTracker.Models;

namespace TaskTracker.Services;

// Puts the task with the nearest due date first
public class DateSort : ITaskSort
{
    public List<TaskItem> Sort(List<TaskItem> tasks)
    {
        // Work on a copy so the original list stays the same
        List<TaskItem> result = new List<TaskItem>(tasks);

        for (int i = 1; i < result.Count; i++)
        {
            TaskItem current = result[i];
            int j = i - 1;

            // Shift tasks with later dates to make room for this one
            while (j >= 0 && result[j].DueDate > current.DueDate)
            {
                result[j + 1] = result[j];
                j--;
            }
            result[j + 1] = current;
        }
        return result;
    }
}