namespace S2V.Core.Interfaces;

/// <summary>Opens a URL in the platform browser or registered handler.</summary>
public interface IExternalUrlLauncher
{
    void OpenUrl(string url);
}
