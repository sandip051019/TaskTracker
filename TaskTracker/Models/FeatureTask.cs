namespace TaskTracker.Models;

// FeatureTask inherits the properties and methods from TaskItem.
public class FeatureTask : TaskItem
{
    public int Points { get; set; }

    // Adds the feature points to the task details.
    public override string GetDetails()
    {
        return "Feature " + base.GetDetails() + $" | Points: {Points}";
    }
}