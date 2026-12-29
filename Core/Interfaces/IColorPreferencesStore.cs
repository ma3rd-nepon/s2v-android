namespace S2V.Core.Interfaces;

/// <summary>Stores the last VMAT recolor chosen by the user.</summary>
public interface IColorPreferencesStore
{
    /// <summary>Returns the saved ARGB color, or null when none is stored.</summary>
    int? LoadLastColor();

    /// <summary>Saves an ARGB color.</summary>
    void SaveLastColor(int argb);
}
