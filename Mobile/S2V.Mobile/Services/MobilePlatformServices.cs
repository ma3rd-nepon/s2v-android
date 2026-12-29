namespace S2V.Mobile.Services;

public static class MobilePlatformServices
{
    public static IFilePickerService FilePicker { get; set; } = new UnsupportedFilePickerService();

    private sealed class UnsupportedFilePickerService : IFilePickerService
    {
        public Task<PickedFile?> PickFileAsync(string title, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<PickedFile?>(null);
        }
    }
}
