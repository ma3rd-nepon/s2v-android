using System.IO;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

public sealed class DesktopStoragePaths : IAppStoragePaths
{
    public string SettingsFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Source2Viewer");
}
