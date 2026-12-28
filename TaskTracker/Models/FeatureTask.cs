namespace TaskTracker.Models;

public class FeatureTask : TaskItem
{
    public int Points { get; set; }

    public override string GetDetails()
    {
        return "Feature " + base.GetDetails() + $" | Points: {Points}";
    }
}