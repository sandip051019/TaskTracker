using System.Text.Json;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Data;

public class FileStorage
{
    // This variable stores the location of the file where tasks are saved.
    private string filePath;

    // This option makes the json file more readable by adding proper indentation.
    private JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    // Constructor that takes the file path when the object is created.
    public FileStorage(string path)
    {
        // Storing the given path in the filePath variable.
        filePath = path;
    }

    // This method is used to save all the tasks into a file.
    public void Save(List<TaskItem> tasks)
    {
        // Converting the task list into json format.
        string json = JsonSerializer.Serialize(tasks, options);

        // Writing the json data into the file.
        File.WriteAllText(filePath, json);

        // Logging a message to show that tasks are saved successfully.
        Logger.Instance.Log("Tasks saved.");
    }

    // This method loads the saved tasks from the file.
    public List<TaskItem> Load()
    {
        // Checking if the task file does not exist.
        if (!File.Exists(filePath))
        {
            // Logging that no task file was found.
            Logger.Instance.Log("No task file found.");

            // Returning an empty list if there is no file.
            return new List<TaskItem>();
        }

        try
        {
            // Logging before starting to load the tasks.
            Logger.Instance.Log("Loading tasks.");

            // Reading all the content from the json file.
            string json = File.ReadAllText(filePath);

            // Converting the json data back into a list of TaskItem.
            // If the result is null then it returns an empty list.
            return JsonSerializer.Deserialize<List<TaskItem>>(json, options) ?? new List<TaskItem>();
        }
        // Catching errors which can happen if the json file has some problem.
        catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is NotSupportedException)
        {
            // Creating a backup copy of the damaged file.
            // True means it will replace the backup if it already exist.
            File.Copy(filePath, filePath + ".bak", true);

            // Logging the error message.
            Logger.Instance.Log("Error: task file is damaged.");

            // Throwing an error to inform that the file is damaged and backup is created.
            throw new InvalidDataException("The task file is damaged. A backup was made.");
        }
    }
}