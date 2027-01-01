namespace TaskTracker.Services;

public class Logger
{
    // Creating a single instance of the Logger class.
    private static Logger instance = new Logger();
    private string filePath = "log.txt";

    // Private constructor so object cannot be created from outside.
    private Logger() { }

    // Gives access to the same Logger instance.
    public static Logger Instance
    {
        get { return instance; }
    }

    // Saves messages into the log file.
    public void Log(string message)
    {
        try
        {
            // Adding current date and time with the message.
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
            File.AppendAllText(filePath, line + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // Showing a message if the log file cannot be written.
            Console.WriteLine("Could not write to the log file.");
        }
    }
}