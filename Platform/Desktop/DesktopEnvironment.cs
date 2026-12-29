using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

public sealed class DesktopEnvironment : IPlatformEnvironment
{
    public bool IsAutomationEnabled { get; set; }

    public string? GpuRendererAndDriver { get; set; }

    public string? ApplicationPath { get; set; } = Environment.ProcessPath;
}
