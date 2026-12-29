namespace S2V.Core.Interfaces;

/// <summary>Finds the Steam installation root using platform-specific locations.</summary>
public interface ISteamPathLocator
{
    /// <summary>Returns the Steam root folder, or null when Steam is not installed or not discoverable.</summary>
    string? FindSteamPath();
}
