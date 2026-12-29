namespace S2V.Core.Interfaces;

/// <summary>Small platform facts that are not part of the application configuration.</summary>
public interface IPlatformEnvironment
{
    /// <summary>Whether the desktop automation server is driving this process.</summary>
    bool IsAutomationEnabled { get; }

    /// <summary>Renderer and driver description for error reports, when a graphics context has been created.</summary>
    string? GpuRendererAndDriver { get; }

    /// <summary>Path of the running application executable or bundle, when applicable.</summary>
    string? ApplicationPath { get; }
}
