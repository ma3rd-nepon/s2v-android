using System.Globalization;

namespace GUI.Utils;

/// <summary>Formatting helpers shared by progress dialogs and export services.</summary>
public static class ProgressFormat
{
    public static string FormatTime(TimeSpan time)
    {
        return time.TotalHours >= 1
            ? time.ToString(@"h\:mm\:ss", CultureInfo.InvariantCulture)
            : time.ToString(@"m\:ss", CultureInfo.InvariantCulture);
    }
}
