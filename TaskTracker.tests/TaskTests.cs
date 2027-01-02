using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.Services;
using Xunit;

namespace TaskTracker.Tests;

public class TaskTests
{
    // Makes a sample task so each test stays short
    private FeatureTask MakeTask(int id, int daysFromToday)
    {
        return new FeatureTask
        {
            Id = id,
            Title = "Test task",
            AssignedTo = "Sam",
            DueDate = DateTime.Today.AddDays(daysFromToday)
        };
    }

    [Fact]
    public void Add_StoresTask()
    {
        TaskRepository repo = new TaskRepository();
        repo.Add(MakeTask(1, 2));

        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Add_DuplicateId_Throws()
    {
        TaskRepository repo = new TaskRepository();
        repo.Add(MakeTask(1, 2));

        Assert.Throws<InvalidOperationException>(() => repo.Add(MakeTask(1, 5)));
    }

    [Fact]
    public void EmptyTitle_Throws()
    {
        Assert.Throws<ArgumentException>(() => new FeatureTask { Title = "" });
    }

    [Fact]
    public void PastTask_IsOverdue()
    {
        Assert.True(MakeTask(1, -1).IsOverdue());
    }

    [Fact]
    public void DateSort_PutsEarliestFirst()
    {
        List<TaskItem> tasks = new List<TaskItem> { MakeTask(1, 5), MakeTask(2, 1) };

        List<TaskItem> result = new DateSort().Sort(tasks);

        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void SearchById_FindsTask()
    {
        List<TaskItem> tasks = new List<TaskItem> { MakeTask(3, 1), MakeTask(1, 1), MakeTask(2, 1) };

        TaskItem? result = new TaskSearch().ById(tasks, 2);

        Assert.NotNull(result);
        Assert.Equal(2, result.Id);
    }
}