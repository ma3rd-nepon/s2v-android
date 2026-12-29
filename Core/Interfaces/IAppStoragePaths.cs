namespace S2V.Core.Interfaces;

/// <summary>Platform directories used for persistent application data.</summary>
public interface IAppStoragePaths
{
    /// <summary>Folder that holds settings, preferences, sessions and other persistent small files.</summary>
    string SettingsFolder { get; }
}
