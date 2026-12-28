namespace TaskTracker.Models;

public class BugTask : TaskItem
{
    public string BugSteps { get; set; } = "";

    public override string GetDetails()
    {
        return "Bug " + base.GetDetails() + $" | Steps: {BugSteps}";
    }
}