using System.Text.Json;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Data;

public class FileStorage
{
    private string filePath;
    private JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    public FileStorage(string path)
    {
        filePath = path;
    }

    public void Save(List<TaskItem> tasks)
    {
        string json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(filePath, json);
        Logger.Instance.Log("Tasks saved.");
    }

    public List<TaskItem> Load()
    {
        if (!File.Exists(filePath))
        {
            Logger.Instance.Log("No task file found.");
            return new List<TaskItem>();
        }

        try
        {
            Logger.Instance.Log("Loading tasks.");
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json, options) ?? new List<TaskItem>();
        }
        catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is NotSupportedException)
        {
            File.Copy(filePath, filePath + ".bak", true);
            Logger.Instance.Log("Error: task file is damaged.");
            throw new InvalidDataException("The task file is damaged. A backup was made.");
        }
    }
}