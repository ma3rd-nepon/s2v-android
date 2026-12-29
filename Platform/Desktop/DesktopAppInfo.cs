using System.Reflection;
using GUI.Utils;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

public sealed class DesktopAppInfo : IAppInfo
{
    public string ProductVersion { get; init; } = "0.0.0";

    public string DisplayVersion { get; init; } = "0.0.0";

    public Settings.UpdateChannel BuildChannel { get; init; } = Settings.UpdateChannel.Dev;

    public bool IsReleaseBuild { get; init; }

    public static DesktopAppInfo FromEntryAssembly(Settings.UpdateChannel? channel = null)
    {
        var assembly = Assembly.GetEntryAssembly();
        var informational = assembly?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";
        var fileVersion = assembly?.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version ?? informational;
        var isRelease = channel == Settings.UpdateChannel.Stable || !informational.Contains('+', StringComparison.Ordinal);

        return new DesktopAppInfo
        {
            ProductVersion = informational,
            DisplayVersion = fileVersion,
            BuildChannel = channel ?? (isRelease ? Settings.UpdateChannel.Stable : Settings.UpdateChannel.Dev),
            IsReleaseBuild = isRelease,
        };
    }
}
