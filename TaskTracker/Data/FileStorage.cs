using System.Text.Json;
using TaskTracker.Models;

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
    }

    public List<TaskItem> Load()
    {
        if (!File.Exists(filePath))
        {
            return new List<TaskItem>();
        }

        try
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json, options) ?? new List<TaskItem>();
        }
        catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is NotSupportedException)
        {
            File.Copy(filePath, filePath + ".bak", true);
            throw new InvalidDataException("The task file is damaged. A backup was made.");
        }
    }
}