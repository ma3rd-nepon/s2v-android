using GUI.Types.Exporter.CharacterAssets;
using GUI.Utils;
using ValvePak;

namespace S2V.Core.Interfaces;

public enum MessageIcon
{
    None,
    Information,
    Warning,
    Error,
}

public enum FileDialogLocation
{
    None,
    OpenDirectory,
    SaveDirectory,
}

public sealed record OutputTypeChoice(string TypeName, int Count, IReadOnlyList<string> OutputTypes, int DefaultIndex);

public sealed record CustomVmdlExportDialogResult(bool Verbose, bool AutoBuild, string ResourceCompilerPath, string GameDir);

public sealed record CharacterExportDialogResult(CharacterLoadout Loadout, CharacterExportOptions Options, string ContentFolder, string? GameFolder);

public sealed record DeadlockHeroExportDialogResult(DeadlockHero Hero, DeadlockHeroExportOptions Options, string ContentFolder);

/// <summary>Request for the platform error dialog, with the copyable technical report.</summary>
public sealed record ErrorDialogRequest(string Heading, string Text, string Report, string Advice, bool SuggestUpdate, bool CanReport);

/// <summary>
/// All user-facing dialogs and prompts needed by the UI-agnostic export and application services.
/// Implemented by the desktop/mobile UI layer.
/// </summary>
public interface IAppInteractionService
{
    Task ShowMessageAsync(string message, string title, MessageIcon icon = MessageIcon.Information);

    Task<bool> ConfirmAsync(string message, string title, MessageIcon icon = MessageIcon.Information);

    Task<bool?> AskYesNoCancelAsync(string message, string title);

    Task<(string? FileName, string? Format)> SaveFileAsync(string title, string defaultName, string? defaultExtension, string filter);

    string? PickFolder(string title, FileDialogLocation location);

    Task<string?> PickFolderAsync(string title, FileDialogLocation location = FileDialogLocation.None);

    IProgressDialog CreateProgressDialog();

    IReadOnlyList<int>? PickOutputTypes(IReadOnlyList<OutputTypeChoice> choices);

    Task<CustomVmdlExportDialogResult?> PickCustomVmdlExportOptionsAsync();

    Task<CharacterExportDialogResult?> PickCharacterExportAsync(ItemsGameCatalog catalog, VrfGuiContext context, Package package);

    Task<DeadlockHeroExportDialogResult?> PickDeadlockHeroAsync(IReadOnlyList<DeadlockHero> heroes);

    void ShowErrorDialog(ErrorDialogRequest request);

    void RefreshUpdateBadge();

    void CopyTextToClipboard(string text);
}
