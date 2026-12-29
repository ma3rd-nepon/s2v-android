namespace S2V.Mobile.Services;

public sealed record PickedFile(string LocalPath, string DisplayName);

public interface IFilePickerService
{
    Task<PickedFile?> PickFileAsync(string title, CancellationToken cancellationToken = default);
}
