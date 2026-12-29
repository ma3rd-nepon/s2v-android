using GUI.Types.Viewers;
using GUI.Utils;
using S2V.Core;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

/// <summary>Installs the desktop implementations of all core platform abstractions.</summary>
public static class DesktopPlatform
{
    public static void Initialize(
        IAppInfo? appInfo = null,
        IAppInteractionService? interaction = null,
        IExternalViewerFactory? externalViewerFactory = null,
        IRendererContextFactory? rendererContextFactory = null)
    {
        PlatformServices.AppInfo = appInfo ?? DesktopAppInfo.FromEntryAssembly();
        PlatformServices.Environment = new DesktopEnvironment();
        PlatformServices.StoragePaths = new DesktopStoragePaths();
        PlatformServices.LogSink = new ConsoleLogSink();
        PlatformServices.SteamPathLocator = new DesktopSteamPathLocator();
        PlatformServices.ColorPreferences = new RegistryColorPreferencesStore();
        PlatformServices.ProcessRunner = new DesktopProcessRunner();
        PlatformServices.ExternalUrlLauncher = new DesktopExternalUrlLauncher();
        PlatformServices.Interaction = interaction ?? new DesktopInteractionService();
        PlatformServices.ExternalViewerFactory = externalViewerFactory;
        PlatformServices.RendererContextFactory = rendererContextFactory ?? new DesktopRendererContextFactory();
    }
}
