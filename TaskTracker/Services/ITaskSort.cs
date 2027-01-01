using TaskTracker.Models;

namespace TaskTracker.Services;

// All sorting classes must have a Sort method
public interface ITaskSort
{
    List<TaskItem> Sort(List<TaskItem> tasks);
}