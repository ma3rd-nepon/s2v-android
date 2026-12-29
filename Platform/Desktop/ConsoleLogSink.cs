using GUI.Utils;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

/// <summary>Desktop console logger used until the Avalonia/mobile UI installs its own sink.</summary>
public sealed class ConsoleLogSink : ILogSink
{
    public void Write(Log.Category category, string component, string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [{category}] [{component}] {message}");
    }
}
