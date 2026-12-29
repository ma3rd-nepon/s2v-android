namespace GUI.Utils;

public static class Log
{
    public enum Category
    {
        DEBUG,
        INFO,
        WARN,
        ERROR,
    }

    private static void Write(Category category, string component, string message)
    {
        if (PlatformServices.LogSink != null)
        {
            PlatformServices.LogSink.Write(category, component, message);
            return;
        }

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [{component}] {message}");
    }

    public static void Debug(string component, string message) => Write(Category.DEBUG, component, message);

    public static void Info(string component, string message) => Write(Category.INFO, component, message);

    public static void Warn(string component, string message) => Write(Category.WARN, component, message);

    public static void Error(string component, string message) => Write(Category.ERROR, component, message);

    public static void ClearConsole() => PlatformServices.LogSink?.Clear();
}
