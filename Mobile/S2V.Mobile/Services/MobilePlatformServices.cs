namespace S2V.Mobile.Services;

public static class MobilePlatformServices
{
    public static IFilePickerService FilePicker { get; set; } = new UnsupportedFilePickerService();

    /// <summary>Root folder shown by the device storage browser on the export screen.</summary>
    public static string StorageRootPath { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>Requests platform storage access needed to browse and write the export destination.</summary>
    public static Func<Task<bool>> EnsureStorageAccessAsync { get; set; } = static () => Task.FromResult(true);

    private sealed class UnsupportedFilePickerService : IFilePickerService
    {
        public Task<PickedFile?> PickFileAsync(string title, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<PickedFile?>(null);
        }
    }
}
