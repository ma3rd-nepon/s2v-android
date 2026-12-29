using GUI.Types.Viewers;
using GUI.Utils;
using S2V.Core.Interfaces;

namespace S2V.Core;

/// <summary>
/// Process-wide platform services. The desktop, Android or iOS entry point installs the
/// implementations before using core services.
/// </summary>
public static class PlatformServices
{
    public static IAppInfo AppInfo { get; set; } = new DefaultAppInfo();

    public static IPlatformEnvironment Environment { get; set; } = new DefaultPlatformEnvironment();

    public static IAppStoragePaths? StoragePaths { get; set; }

    public static ILogSink? LogSink { get; set; }

    public static ISteamPathLocator? SteamPathLocator { get; set; }

    public static IColorPreferencesStore? ColorPreferences { get; set; }

    public static IProcessRunner? ProcessRunner { get; set; }

    public static IExternalUrlLauncher? ExternalUrlLauncher { get; set; }

    public static IRendererContextFactory? RendererContextFactory { get; set; }

    public static IAppInteractionService? Interaction { get; set; }

    public static IExternalViewerFactory? ExternalViewerFactory { get; set; }

    public static IAppInteractionService RequireInteraction()
        => Interaction ?? throw new InvalidOperationException("PlatformServices.Interaction must be configured by the platform UI.");

    private sealed class DefaultAppInfo : IAppInfo
    {
        public string ProductVersion => "0.0.0";

        public string DisplayVersion => ProductVersion;

        public Settings.UpdateChannel BuildChannel => Settings.UpdateChannel.Dev;

        public bool IsReleaseBuild => false;
    }

    private sealed class DefaultPlatformEnvironment : IPlatformEnvironment
    {
        public bool IsAutomationEnabled => false;

        public string? GpuRendererAndDriver => null;

        public string? ApplicationPath => null;
    }
}
