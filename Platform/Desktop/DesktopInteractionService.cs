using GUI.Types.Exporter.CharacterAssets;
using GUI.Utils;
using S2V.Core.Interfaces;
using ValvePak;

namespace S2V.Platform.Desktop;

/// <summary>
/// Desktop placeholder for UI interaction. A real Avalonia desktop front end or the mobile UI
/// replaces this implementation; it deliberately performs no windowing work.
/// </summary>
public sealed class DesktopInteractionService : IAppInteractionService
{
    public Task ShowMessageAsync(string message, string title, MessageIcon icon = MessageIcon.Information)
    {
        Console.WriteLine($"[{icon}] {title}: {message}");
        return Task.CompletedTask;
    }

    public Task<bool> ConfirmAsync(string message, string title, MessageIcon icon = MessageIcon.Information)
    {
        Console.WriteLine($"[{icon}] {title}: {message}");
        return Task.FromResult(false);
    }

    public Task<bool?> AskYesNoCancelAsync(string message, string title)
    {
        Console.WriteLine($"{title}: {message}");
        return Task.FromResult<bool?>(null);
    }

    public Task<(string? FileName, string? Format)> SaveFileAsync(string title, string defaultName, string? defaultExtension, string filter)
    {
        return Task.FromResult<(string?, string?)>((null, null));
    }

    public string? PickFolder(string title, FileDialogLocation location) => null;

    public Task<string?> PickFolderAsync(string title, FileDialogLocation location = FileDialogLocation.None)
        => Task.FromResult<string?>(null);

    public IProgressDialog CreateProgressDialog() => new HeadlessProgressDialog();

    public IReadOnlyList<int>? PickOutputTypes(IReadOnlyList<OutputTypeChoice> choices) => null;

    public Task<CustomVmdlExportDialogResult?> PickCustomVmdlExportOptionsAsync()
        => Task.FromResult<CustomVmdlExportDialogResult?>(null);

    public Task<CharacterExportDialogResult?> PickCharacterExportAsync(ItemsGameCatalog catalog, VrfGuiContext context, Package package)
        => Task.FromResult<CharacterExportDialogResult?>(null);

    public Task<DeadlockHeroExportDialogResult?> PickDeadlockHeroAsync(IReadOnlyList<DeadlockHero> heroes)
        => Task.FromResult<DeadlockHeroExportDialogResult?>(null);

    public void ShowErrorDialog(ErrorDialogRequest request)
    {
        Console.Error.WriteLine($"{request.Heading}: {request.Text}");
        Console.Error.WriteLine(request.Report);
    }

    public void RefreshUpdateBadge()
    {
    }

    public void CopyTextToClipboard(string text)
    {
    }
}
