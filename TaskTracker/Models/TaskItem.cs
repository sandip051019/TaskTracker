using System.Text.Json.Serialization;

namespace TaskTracker.Models;

[JsonDerivedType(typeof(FeatureTask), "feature")]
[JsonDerivedType(typeof(BugTask), "bug")]
public abstract class TaskItem
{
    private string title = "";
    private string assignedTo = "";

    public int Id { get; set; }
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public Status Status { get; set; }

    public string Title
    {
        get { return title; }
        set { title = CheckEmpty(value); }
    }

    public string AssignedTo
    {
        get { return assignedTo; }
        set { assignedTo = CheckEmpty(value); }
    }

    public bool IsOverdue()
    {
        return Status != Status.Done && DueDate < DateTime.Today;
    }

    public virtual string GetDetails()
    {
        return $"{Id}. {Title} | {AssignedTo} | {DueDate:yyyy-MM-dd} | {Priority} | {Status}";
    }

    private string CheckEmpty(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("This field cannot be empty.");
        }
        return text;
    }
}