namespace TaskTracker.Services;

public class Logger
{
    private static Logger instance = new Logger();
    private string filePath = "log.txt";

    private Logger() { }

    public static Logger Instance
    {
        get { return instance; }
    }

    public void Log(string message)
    {
        try
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
            File.AppendAllText(filePath, line + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine("Could not write to the log file.");
        }
    }
}