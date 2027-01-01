namespace TaskTracker.Models;

// BugTask is a child class of TaskItem.
public class BugTask : TaskItem
{
    public string BugSteps { get; set; } = "";

    // Overrides the GetDetails method to include bug steps.
    public override string GetDetails()
    {
        return "Bug " + base.GetDetails() + $" | Steps: {BugSteps}";
    }
}