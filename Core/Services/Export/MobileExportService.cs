using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GUI.Types.PackageViewer;
using GUI.Utils;
using ValvePak;

namespace GUI.Types.Exporter;

/// <summary>One selectable output format shown in the mobile export settings.</summary>
/// <param name="Label">Format name shown to the user.</param>
/// <param name="OutputFormat">Output format passed to the exporter, or null for "Do not export".</param>
public sealed record MobileExportFormatOption(string Label, string? OutputFormat);

/// <summary>Format settings for all files of one package file type in the selected export target.</summary>
/// <param name="TypeName">Package entry type name, for example <c>vmdl_c</c>.</param>
/// <param name="Count">Number of files of this type in the selected export target.</param>
/// <param name="CanSelectFormat">Whether the format can be chosen by the user.</param>
/// <param name="DefaultOutputFormat">Output format used when the user does not choose another one.</param>
/// <param name="FixedFormatText">Human readable format shown when there is no choice.</param>
/// <param name="Options">Selectable formats; contains more than one item only when <paramref name="CanSelectFormat"/> is true.</param>
public sealed record MobileExportFormatSetting(
    string TypeName,
    int Count,
    bool CanSelectFormat,
    string DefaultOutputFormat,
    string FixedFormatText,
    IReadOnlyList<MobileExportFormatOption> Options);

/// <summary>Progress reported by the mobile export service.</summary>
public sealed record MobileExportProgress(string Text, int Current, int Total);

/// <summary>Result of a completed mobile export.</summary>
public sealed record MobileExportResult(int Total, int Processed, int Failed, string? FirstFailedFile, string? FirstFailureMessage);

/// <summary>
/// Dialog-free export entry point for mobile front ends. It lets the UI choose destination folder and output
/// formats explicitly, reports progress through <see cref="IProgress{T}"/> and cancels through a token.
/// </summary>
public static class MobileExportService
{
    private sealed class ItemAdapter : IBetterBaseItem
    {
        public ItemAdapter(PackageEntry entry)
        {
            PackageEntry = entry;
        }

        public ItemAdapter(VirtualPackageNode folder)
        {
            PkgNode = folder;
        }

        public PackageEntry? PackageEntry { get; }

        public VirtualPackageNode? PkgNode { get; }
    }

    /// <summary>
    /// Computes the format settings for the selected file or folder. <paramref name="decompile"/> selects
    /// between "export as is" and "decompile &amp; export".
    /// </summary>
    public static IReadOnlyList<MobileExportFormatSetting> GetFormatSettings(PackageEntry? file, VirtualPackageNode? folder, bool decompile)
    {
        var types = new Dictionary<string, int>(StringComparer.Ordinal);

        if (file is not null)
        {
            AddType(types, file.TypeName);
        }
        else if (folder is not null)
        {
            CollectFolderTypes(folder, types);
        }

        var settings = new List<MobileExportFormatSetting>(types.Count);

        foreach (var (typeName, count) in types.OrderByDescending(static pair => pair.Value).ThenBy(static pair => pair.Key, StringComparer.OrdinalIgnoreCase))
        {
            settings.Add(CreateFormatSetting(typeName, count, decompile));
        }

        return settings;
    }

    /// <summary>
    /// Exports the selected file or folder into <paramref name="destinationDirectory"/> without platform dialogs.
    /// </summary>
    /// <param name="selectedFormats">Output format per package file type; a null value means the type is skipped.</param>
    public static async Task<MobileExportResult> ExportAsync(
        Package package,
        VrfGuiContext context,
        PackageEntry? file,
        VirtualPackageNode? folder,
        bool decompile,
        string destinationDirectory,
        IReadOnlyDictionary<string, string?>? selectedFormats = null,
        IProgress<MobileExportProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(context);

        if (file is null && folder is null)
        {
            throw new ArgumentException("A file or folder must be selected for export.");
        }

        if (string.IsNullOrWhiteSpace(destinationDirectory))
        {
            throw new ArgumentException("A destination folder must be selected for export.", nameof(destinationDirectory));
        }

        Directory.CreateDirectory(destinationDirectory);

        if (context.CurrentPackage is null)
        {
            context.CurrentPackage = package;
        }

        var exportData = new ExportData
        {
            VrfGuiContext = context,
        };

        var exporter = new PackageExporter(exportData, destinationDirectory, decompile);
        IBetterBaseItem item = file is not null ? new ItemAdapter(file) : new ItemAdapter(folder!);

        exporter.QueueSelection(item, includeSubfolders: true, keepPackageStructure: false);

        if (decompile)
        {
            var settings = GetFormatSettings(file, folder, decompile: true);

            foreach (var setting in settings)
            {
                string? outputFormat;

                if (selectedFormats is not null && selectedFormats.TryGetValue(setting.TypeName, out var chosen))
                {
                    // A null choice is the "Do not export" option.
                    outputFormat = string.IsNullOrWhiteSpace(chosen) ? null : chosen;
                }
                else
                {
                    outputFormat = setting.DefaultOutputFormat;
                }

                exporter.SetOutputFormat(setting.TypeName, outputFormat);
            }
        }

        return await exporter.ExecuteMobileAsync(destinationDirectory, progress, cancellationToken).ConfigureAwait(false);
    }

    private static void CollectFolderTypes(VirtualPackageNode folder, Dictionary<string, int> types)
    {
        foreach (var file in folder.Files)
        {
            AddType(types, file.TypeName);
        }

        foreach (var child in folder.Folders.Values)
        {
            CollectFolderTypes(child, types);
        }
    }

    private static void AddType(Dictionary<string, int> types, string typeName)
    {
        typeName = string.IsNullOrWhiteSpace(typeName) ? "bin" : typeName;
        types[typeName] = types.TryGetValue(typeName, out var count) ? count + 1 : 1;
    }

    private static MobileExportFormatSetting CreateFormatSetting(string typeName, int count, bool decompile)
    {
        var originalFormat = "." + typeName;

        if (!decompile)
        {
            // Exporting as is keeps the original package bytes and extension; there is no format choice.
            return new MobileExportFormatSetting(typeName, count, false, typeName, originalFormat, []);
        }

        var outputTypes = PackageExporter.GetOutputTypes(typeName, out _);
        var formats = outputTypes.Skip(1).ToList();

        if (formats.Count <= 1)
        {
            var fixedFormat = formats.Count == 1 ? formats[0] : typeName;
            return new MobileExportFormatSetting(typeName, count, false, fixedFormat, FormatLabel(fixedFormat), []);
        }

        var options = new List<MobileExportFormatOption>(formats.Count + 1)
        {
            new("Do not export", null),
        };

        options.AddRange(formats.Select(static format => new MobileExportFormatOption(FormatLabel(format), format)));

        return new MobileExportFormatSetting(typeName, count, true, formats[0], FormatLabel(formats[0]), options);
    }

    private static string FormatLabel(string format)
    {
        return format is "image" or "sound" ? format : "." + format;
    }
}
