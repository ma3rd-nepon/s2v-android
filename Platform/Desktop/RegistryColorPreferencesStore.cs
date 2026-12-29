using Microsoft.Win32;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

/// <summary>Desktop implementation of the VMAT recolor preference, stored in the Windows registry.</summary>
public sealed class RegistryColorPreferencesStore : IColorPreferencesStore
{
    public int? LoadLastColor()
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Source2Viewer");
            return key?.GetValue("CharacterLastColor") is int argb ? argb : null;
        }
        catch
        {
            return null;
        }
    }

    public void SaveLastColor(int argb)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"Software\Source2Viewer");
            key?.SetValue("CharacterLastColor", argb, RegistryValueKind.DWord);
        }
        catch
        {
        }
    }
}
