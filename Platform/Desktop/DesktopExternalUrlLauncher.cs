using System.Diagnostics;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

public sealed class DesktopExternalUrlLauncher : IExternalUrlLauncher
{
    public void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }
}
