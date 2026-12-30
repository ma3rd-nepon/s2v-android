using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GUI.Types.Exporter;
using GUI.Types.PackageViewer;
using GUI.Utils;
using S2V.Mobile.Models;
using S2V.Mobile.Navigation;
using S2V.Mobile.Services;
using ValvePak;

namespace S2V.Mobile.ViewModels;

public sealed partial class ExportViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly Package _package;
    private readonly VrfGuiContext _context;
    private readonly PackageEntry? _file;
    private readonly VirtualPackageNode? _folder;
    private readonly bool _decompile;
    private readonly string _storageRootPath;
    private CancellationTokenSource? _exportCancellation;

    public ExportViewModel(
        INavigationService navigation,
        Package package,
        VrfGuiContext context,
        PackageEntry? file,
        VirtualPackageNode? folder,
        bool decompile)
    {
        _navigation = navigation;
        _package = package;
        _context = context;
        _file = file;
        _folder = folder;
        _decompile = decompile;
        Title = "Export";

        if (file is not null)
        {
            TargetName = file.GetFileName();
            TargetPath = file.GetFullPath();
            TargetSizeText = ByteSizeFormatter.Format(file.TotalLength);
        }
        else if (folder is not null)
        {
            TargetName = folder.Parent is null ? "/" : folder.Name;
            var path = folder.GetFullPath();
            TargetPath = path.Length == 0 ? "/" : path;
        }

        ModeTitle = decompile ? "Decompile & export" : "Export as is";
        IsSingleFileExport = file is not null;

        var settings = MobileExportService.GetFormatSettings(file, folder, decompile);
        foreach (var setting in settings)
        {
            var displayName = IsSingleFileExport
                ? TargetName
                : $"{setting.Count} {(setting.Count == 1 ? "file" : "files")} • {setting.TypeName}";
            var sizeText = IsSingleFileExport ? TargetSizeText : string.Empty;
            var viewModel = new ExportFormatSettingViewModel(setting, displayName, sizeText);
            viewModel.PropertyChanged += OnFormatSettingPropertyChanged;
            FormatSettings.Add(viewModel);
        }

        var root = MobilePlatformServices.StorageRootPath;
        if (string.IsNullOrWhiteSpace(root))
        {
            root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        if (string.IsNullOrWhiteSpace(root))
        {
            root = Environment.CurrentDirectory;
        }

        _storageRootPath = root;
        LoadStorageDirectory(root);
    }

    public ObservableCollection<StorageRow> StorageRows { get; } = [];

    public ObservableCollection<ExportFormatSettingViewModel> FormatSettings { get; } = [];

    [ObservableProperty]
    public partial string CurrentStoragePath { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StorageStatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ProgressText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int ProgressValue { get; set; }

    [ObservableProperty]
    public partial int ProgressMaximum { get; set; } = 1;

    [ObservableProperty]
    public partial bool IsExporting { get; set; }

    public string TargetName { get; } = string.Empty;

    public string TargetPath { get; } = string.Empty;

    public string TargetSizeText { get; } = string.Empty;

    public string ModeTitle { get; } = string.Empty;

    public bool IsSingleFileExport { get; }

    public bool HasStorageStatus => !string.IsNullOrWhiteSpace(StorageStatusMessage);

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool HasProgressText => !string.IsNullOrWhiteSpace(ProgressText);

    public bool HasFormatSettings => FormatSettings.Count > 0;

    public bool HasNoFormatSettings => !HasFormatSettings;

    public bool HasExportableFormats => FormatSettings.Any(static setting => !setting.CanSelectFormat || setting.SelectedOption?.OutputFormat is not null);

    public bool HasNoExportableFormats => HasFormatSettings && !HasExportableFormats;

    public bool CanExport => !IsExporting
        && HasFormatSettings
        && HasExportableFormats
        && !string.IsNullOrWhiteSpace(CurrentStoragePath)
        && Directory.Exists(CurrentStoragePath);

    private void OnFormatSettingPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ExportFormatSettingViewModel.SelectedOption))
        {
            OnPropertyChanged(nameof(HasExportableFormats));
            OnPropertyChanged(nameof(HasNoExportableFormats));
            OnPropertyChanged(nameof(CanExport));
        }
    }

    partial void OnStorageStatusMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasStorageStatus));
    }

    partial void OnStatusMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasStatusMessage));
    }

    partial void OnProgressTextChanged(string value)
    {
        OnPropertyChanged(nameof(HasProgressText));
    }

    partial void OnCurrentStoragePathChanged(string value)
    {
        OnPropertyChanged(nameof(CanExport));
    }

    partial void OnIsExportingChanged(bool value)
    {
        OnPropertyChanged(nameof(CanExport));
    }

    public void LoadStorageDirectory(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        try
        {
            var fullPath = Path.GetFullPath(path);
            if (!Directory.Exists(fullPath))
            {
                StorageStatusMessage = $"Folder not found: {fullPath}";
                return;
            }

            var rows = new List<StorageRow>();
            var parent = Directory.GetParent(fullPath);

            if (parent is not null)
            {
                rows.Add(new StorageRow
                {
                    Name = ".. Up",
                    FullPath = parent.FullName,
                    IsParent = true,
                    IsFolder = true,
                    Type = "Parent folder",
                });
            }

            foreach (var directory in Directory.GetDirectories(fullPath).OrderBy(static item => Path.GetFileName(item), StringComparer.OrdinalIgnoreCase))
            {
                rows.Add(new StorageRow
                {
                    Name = Path.GetFileName(directory),
                    FullPath = directory,
                    IsFolder = true,
                    Type = "Folder",
                });
            }

            foreach (var file in Directory.GetFiles(fullPath).OrderBy(static item => Path.GetFileName(item), StringComparer.OrdinalIgnoreCase))
            {
                var info = new FileInfo(file);
                rows.Add(new StorageRow
                {
                    Name = info.Name,
                    FullPath = info.FullName,
                    IsFolder = false,
                    Type = string.IsNullOrWhiteSpace(info.Extension) ? "File" : info.Extension,
                    Size = info.Length,
                });
            }

            StorageRows.Clear();
            foreach (var row in rows)
            {
                StorageRows.Add(row);
            }

            CurrentStoragePath = fullPath;
            StorageStatusMessage = string.Empty;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            StorageStatusMessage = $"Could not open folder: {exception.Message}";
        }

        OnPropertyChanged(nameof(CanExport));
    }

    public void OpenStorageRow(StorageRow? row)
    {
        if (row?.IsFolder == true)
        {
            LoadStorageDirectory(row.FullPath);
        }
    }

    public async Task EnsureStorageAccessAsync()
    {
        bool granted;
        try
        {
            granted = await MobilePlatformServices.EnsureStorageAccessAsync();
        }
        catch
        {
            granted = false;
        }

        if (granted)
        {
            LoadStorageDirectory(_storageRootPath);
        }
        else
        {
            StorageStatusMessage = "Storage access was not granted. Allow file access for the app in system settings.";
        }
    }

    [RelayCommand]
    private async Task ExportAsync()
    {
        if (IsExporting || !CanExport)
        {
            return;
        }

        bool storageGranted;
        try
        {
            storageGranted = await MobilePlatformServices.EnsureStorageAccessAsync();
        }
        catch
        {
            storageGranted = false;
        }

        if (!storageGranted)
        {
            StatusMessage = "Storage access denied. Allow file access for the app in system settings.";
            return;
        }

        var selectedFormats = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var setting in FormatSettings)
        {
            selectedFormats[setting.TypeName] = setting.CanSelectFormat
                ? setting.SelectedOption?.OutputFormat
                : setting.DefaultOutputFormat;
        }

        _exportCancellation?.Dispose();
        _exportCancellation = new CancellationTokenSource();
        var cancellationToken = _exportCancellation.Token;

        IsExporting = true;
        ProgressValue = 0;
        ProgressMaximum = 1;
        ProgressText = "Preparing export...";
        StatusMessage = string.Empty;

        var progress = new Progress<MobileExportProgress>(update =>
        {
            ProgressText = update.Text;
            ProgressMaximum = Math.Max(1, update.Total);
            ProgressValue = Math.Min(update.Current, ProgressMaximum);
        });

        try
        {
            var result = await MobileExportService.ExportAsync(
                _package,
                _context,
                _file,
                _folder,
                _decompile,
                CurrentStoragePath,
                selectedFormats,
                progress,
                cancellationToken);

            if (result.Failed > 0)
            {
                var exported = Math.Max(0, result.Processed - result.Failed);
                StatusMessage = $"Exported {exported} of {result.Total} file(s), {result.Failed} failed. First: {result.FirstFailedFile}: {result.FirstFailureMessage}";
            }
            else
            {
                StatusMessage = $"Export completed: {result.Processed} file(s) exported to {CurrentStoragePath}";
            }
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Export canceled.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Export failed: {exception.Message}";
        }
        finally
        {
            IsExporting = false;
            ProgressText = string.Empty;
        }
    }

    [RelayCommand]
    private void CancelExport()
    {
        _exportCancellation?.Cancel();
        _navigation.GoBack();
    }
}
