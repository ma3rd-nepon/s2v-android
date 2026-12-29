using GUI.Utils;

namespace S2V.Core.Interfaces;

/// <summary>Application version and build-channel information supplied by the platform entry point.</summary>
public interface IAppInfo
{
    string ProductVersion { get; }

    string DisplayVersion { get; }

    Settings.UpdateChannel BuildChannel { get; }

    bool IsReleaseBuild { get; }
}
