using TaskTracker.Models;

namespace TaskTracker.Data;

public interface ITaskRepository
{
    void Add(TaskItem task);
    TaskItem FindById(int id);
    void Update(int id, string title, string assignedTo, DateTime dueDate, Priority priority);
    void UpdateStatus(int id, Status status);
    List<TaskItem> GetAll();
}