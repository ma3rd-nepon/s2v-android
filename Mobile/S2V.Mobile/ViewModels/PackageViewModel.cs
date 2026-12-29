using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GUI.Types.PackageViewer;
using S2V.Mobile.Models;
using S2V.Mobile.Services;
using ValvePak;

namespace S2V.Mobile.ViewModels;

public partial class PackageViewModel : ViewModelBase
{
    private readonly IFilePickerService _filePicker;
    private Package? _package;
    private VirtualPackageNode? _virtualRoot;

    public PackageViewModel(IFilePickerService filePicker)
    {
        _filePicker = filePicker;
        Title = "Package";
    }

    public ObservableCollection<PackageFolderNode> Folders { get; } = [];

    public ObservableCollection<PackageRow> Rows { get; } = [];

    [ObservableProperty]
    public partial string CurrentPath { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PackageName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Summary { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial bool IsPackageLoaded { get; set; }

    public bool IsPackageNotLoaded => !IsPackageLoaded;

    public bool IsNotBusy => !IsBusy;

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    partial void OnIsPackageLoadedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsPackageNotLoaded));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotBusy));
    }

    partial void OnStatusMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasStatusMessage));
    }

    [RelayCommand]
    private async Task OpenVpkAsync()
    {
        if (IsBusy)
        {
            return;
        }

        PickedFile? picked;

        try
        {
            picked = await _filePicker.PickFileAsync("Select a VPK package");
        }
        catch (Exception exception)
        {
            StatusMessage = $"Could not open the file picker: {exception.Message}";
            return;
        }

        if (picked is null)
        {
            return;
        }

        IsBusy = true;
        StatusMessage = "Reading package...";

        try
        {
            var loaded = await Task.Run(() => PackageService.Load(picked.LocalPath));
            var previousPackage = _package;

            _package = loaded.Package;
            _virtualRoot = loaded.Root;
            PackageName = picked.DisplayName;
            Summary = $"{loaded.FolderCount} folders, {loaded.FileCount} files, {ByteSizeFormatter.Format(loaded.Root.TotalSize)}";

            Folders.Clear();
            foreach (var folder in loaded.Root.Folders.Values.OrderBy(static folder => folder.Name, StringComparer.OrdinalIgnoreCase))
            {
                Folders.Add(new PackageFolderNode(folder));
            }

            DisplayFolder(loaded.Root);
            IsPackageLoaded = true;
            StatusMessage = "Ready";

            previousPackage?.Dispose();
        }
        catch (Exception exception)
        {
            StatusMessage = $"Failed to open VPK: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void OpenFolder(VirtualPackageNode? folder)
    {
        if (folder is null)
        {
            return;
        }

        DisplayFolder(folder);
        StatusMessage = "Ready";
    }

    public void OpenRow(PackageRow? row)
    {
        if (row?.FolderNode is not null)
        {
            DisplayFolder(row.FolderNode);
            StatusMessage = "Ready";
        }
    }

    [RelayCommand]
    private void NavigateToPath(string? path)
    {
        if (_virtualRoot is null)
        {
            return;
        }

        var node = _virtualRoot;
        var inputPath = (path ?? string.Empty)
            .Replace('\\', Package.DirectorySeparatorChar)
            .Trim(Package.DirectorySeparatorChar);

        if (inputPath.Length > 0)
        {
            foreach (var segment in inputPath.Split(Package.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
            {
                if (node.Folders.TryGetValue(segment, out var nextNode))
                {
                    node = nextNode;
                    continue;
                }

                var matchedNode = node.Folders.Values.FirstOrDefault(
                    folder => string.Equals(folder.Name, segment, StringComparison.OrdinalIgnoreCase));

                if (matchedNode is null)
                {
                    StatusMessage = $"Folder not found: {segment}";
                    return;
                }

                node = matchedNode;
            }
        }

        DisplayFolder(node);
        StatusMessage = "Ready";
    }

    private void DisplayFolder(VirtualPackageNode node)
    {
        CurrentPath = GetFolderPath(node);
        Rows.Clear();

        if (node.Parent is not null)
        {
            Rows.Add(new PackageRow
            {
                Name = ".. Up",
                Size = node.Parent.TotalSize,
                Type = "Parent folder",
                IsParent = true,
                FolderNode = node.Parent,
            });
        }

        foreach (var folder in node.Folders.Values.OrderBy(static folder => folder.Name, StringComparer.OrdinalIgnoreCase))
        {
            Rows.Add(new PackageRow
            {
                Name = folder.Name,
                Size = folder.TotalSize,
                Type = "Folder",
                FolderNode = folder,
            });
        }

        foreach (var file in node.Files.OrderBy(static file => file.GetFileName(), StringComparer.OrdinalIgnoreCase))
        {
            Rows.Add(new PackageRow
            {
                Name = file.GetFileName(),
                Size = file.TotalLength,
                Type = string.IsNullOrWhiteSpace(file.TypeName) ? "File" : file.TypeName,
                Entry = file,
            });
        }
    }

    private static string GetFolderPath(VirtualPackageNode node)
    {
        var path = node.GetFullPath();
        return path.Length == 0 ? string.Empty : $"{path}{Package.DirectorySeparatorChar}";
    }
}
