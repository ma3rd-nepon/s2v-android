using S2V.Mobile.Services;

namespace S2V.Mobile.Android.Platform;

public sealed class AndroidFilePickerService : IFilePickerService
{
    public async Task<PickedFile?> PickFileAsync(string title, CancellationToken cancellationToken = default)
    {
        var activity = MainActivity.Current ?? throw new InvalidOperationException("Android activity is not available.");
        var uri = await activity.PickFileAsync(title, cancellationToken);

        if (uri is null)
        {
            return null;
        }

        var displayName = GetDisplayName(activity, uri) ?? "package.vpk";
        var safeName = Path.GetFileName(displayName);
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = "package.vpk";
        }

        var importsDirectory = Path.Combine(activity.CacheDir!.AbsolutePath, "imports");
        Directory.CreateDirectory(importsDirectory);
        var localPath = Path.Combine(importsDirectory, $"{Guid.NewGuid():N}_{safeName}");

        var resolver = activity.ContentResolver ?? throw new InvalidOperationException("Android content resolver is not available.");
        using var input = resolver.OpenInputStream(uri) ?? throw new IOException("Could not open the selected document.");
        using var output = new FileStream(localPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await input.CopyToAsync(output, cancellationToken);

        return new PickedFile(localPath, displayName);
    }

    private static string? GetDisplayName(MainActivity activity, global::Android.Net.Uri uri)
    {
        var resolver = activity.ContentResolver;
        if (resolver is null)
        {
            return null;
        }

        using var cursor = resolver.Query(uri, ["_display_name"], null, null, null);
        if (cursor is null || !cursor.MoveToFirst())
        {
            return null;
        }

        var columnIndex = cursor.GetColumnIndex("_display_name");
        return columnIndex >= 0 ? cursor.GetString(columnIndex) : null;
    }
}
