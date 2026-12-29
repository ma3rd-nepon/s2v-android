using S2V.Platform.Desktop;

namespace S2V.Desktop;

internal static class Program
{
    public static int Main(string[] args)
    {
        DesktopPlatform.Initialize();
        Console.WriteLine("S2V desktop entry point placeholder. Mobile UI development has not started yet.");
        return 0;
    }
}
