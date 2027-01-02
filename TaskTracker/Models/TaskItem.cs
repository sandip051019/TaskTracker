using System.Text.Json.Serialization;

namespace TaskTracker.Models;

// Base class for all types of tasks.
[JsonDerivedType(typeof(FeatureTask), "feature")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(GeneralTask), "general")]
public abstract class TaskItem
{
    private string title = "";
    private string assignedTo = "";

    public int Id { get; set; }
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public Status Status { get; set; }

    // Gets and sets the task title.
    public string Title
    {
        get { return title; }
        set { title = CheckEmpty(value); }
    }

    // Gets and sets the person assigned to the task.
    public string AssignedTo
    {
        get { return assignedTo; }
        set { assignedTo = CheckEmpty(value); }
    }

    // Checks if the task is overdue and not completed.
    public bool IsOverdue()
    {
        return Status != Status.Done && DueDate < DateTime.Today;
    }

    // Returns all the main details of the task.
    public virtual string GetDetails()
    {
        return $"{Id}. {Title} | {AssignedTo} | {DueDate:yyyy-MM-dd} | {Priority} | {Status}";
    }

    // Checks if the given text is empty or only contains spaces.
    private string CheckEmpty(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("This field cannot be empty.");
        }
        return text;
    }
}