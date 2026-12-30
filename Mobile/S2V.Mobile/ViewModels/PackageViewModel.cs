using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GUI.Types.PackageViewer;
using GUI.Utils;
using S2V.Mobile.Models;
using S2V.Mobile.Navigation;
using S2V.Mobile.Services;
using ValvePak;

namespace S2V.Mobile.ViewModels;

public partial class PackageViewModel : ViewModelBase
{
    private readonly IFilePickerService _filePicker;
    private readonly INavigationService _navigation;
    private readonly Dictionary<VirtualPackageNode, PackageTreeNode> _folderTreeNodes = [];
    private Package? _package;
    private VirtualPackageNode? _virtualRoot;
    private VirtualPackageNode? _currentFolder;
    private PackageTreeNode? _treeRoot;
    private PackageTreeNode? _currentTreeNode;
    private VrfGuiContext? _guiContext;
    private VirtualPackageNode? _searchScopeFolder;
    private PackageEntry? _contextMenuEntry;
    private VirtualPackageNode? _contextMenuFolder;
    private string _contextMenuTargetName = string.Empty;
    private bool _suppressSearchRefresh;

    public PackageViewModel(IFilePickerService filePicker, INavigationService navigation)
    {
        _filePicker = filePicker;
        _navigation = navigation;
        Title = "Package";
    }

    public ObservableCollection<PackageRow> Rows { get; } = [];

    public ObservableCollection<PackageTreeNode> SidebarNodes { get; } = [];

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

    [ObservableProperty]
    public partial bool IsSidebarOpen { get; set; }

    [ObservableProperty]
    public partial bool IsVpkMenuExpanded { get; set; }

    [ObservableProperty]
    public partial bool IsExplorerMenuExpanded { get; set; }

    [ObservableProperty]
    public partial bool IsTreeViewExpanded { get; set; }

    [ObservableProperty]
    public partial bool IsContextMenuOpen { get; set; }

    [ObservableProperty]
    public partial bool IsSearchMode { get; set; }

    [ObservableProperty]
    public partial string SearchQuery { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NoticeMessage { get; set; } = string.Empty;

    public bool IsPackageNotLoaded => !IsPackageLoaded;

    public bool IsNotBusy => !IsBusy;

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool IsNavigationMode => !IsSearchMode;

    public bool HasNotice => !string.IsNullOrWhiteSpace(NoticeMessage);

    public string VpkMenuArrow => IsVpkMenuExpanded ? "▾" : "▸";

    public string ExplorerMenuArrow => IsExplorerMenuExpanded ? "▾" : "▸";

    public string TreeViewArrow => IsTreeViewExpanded ? "▾" : "▸";

    public string SearchPlaceholder => _searchScopeFolder is null
        ? "Search files by name"
        : $"Search in {GetFolderPath(_searchScopeFolder)}";

    public bool IsContextMenuFolder => _contextMenuFolder is not null;

    public string ContextMenuHeader => _contextMenuTargetName.Length == 0
        ? string.Empty
        : $"{_contextMenuTargetName} • {(_contextMenuFolder is not null ? "Folder" : "File")}";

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

    partial void OnIsVpkMenuExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(VpkMenuArrow));
    }

    partial void OnIsExplorerMenuExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(ExplorerMenuArrow));
    }

    partial void OnIsTreeViewExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(TreeViewArrow));
    }

    partial void OnIsSearchModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNavigationMode));
    }

    partial void OnSearchQueryChanged(string value)
    {
        if (!_suppressSearchRefresh && IsPackageLoaded)
        {
            RefreshWorkspace();
        }
    }

    partial void OnNoticeMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasNotice));
    }

    [RelayCommand]
    private void OpenSidebar()
    {
        IsSidebarOpen = true;
    }

    [RelayCommand]
    private void CloseSidebar()
    {
        IsSidebarOpen = false;
    }

    [RelayCommand]
    private void ToggleVpkMenu()
    {
        IsVpkMenuExpanded = !IsVpkMenuExpanded;
    }

    [RelayCommand]
    private void ToggleExplorerMenu()
    {
        IsExplorerMenuExpanded = !IsExplorerMenuExpanded;
    }

    [RelayCommand]
    private void ToggleTreeView()
    {
        IsTreeViewExpanded = !IsTreeViewExpanded;
    }

    [RelayCommand]
    private void ToggleSearch()
    {
        if (!IsPackageLoaded)
        {
            return;
        }

        if (IsSearchMode)
        {
            ExitSearch();
            RefreshWorkspace();
        }
        else
        {
            _searchScopeFolder = null;
            NotifySearchScopeChanged();
            SearchQuery = string.Empty;
            IsSearchMode = true;
        }
    }

    [RelayCommand]
    private async Task ShowNotImplementedAsync()
    {
        NoticeMessage = "Пока не реализовано";
        var message = NoticeMessage;
        await Task.Delay(TimeSpan.FromSeconds(2));
        if (NoticeMessage == message)
        {
            NoticeMessage = string.Empty;
        }
    }

    public void OpenContextMenuForRow(PackageRow? row)
    {
        if (row is null || row.IsParent)
        {
            return;
        }

        if (row.Entry is not null)
        {
            OpenContextMenuForFile(row.Entry);
        }
        else if (row.FolderNode is not null)
        {
            OpenContextMenuForFolder(row.FolderNode);
        }
    }

    public void OpenContextMenuForNode(PackageTreeNode? node)
    {
        if (node?.FolderNode is not null)
        {
            OpenContextMenuForFolder(node.FolderNode);
        }
        else if (node?.Entry is not null)
        {
            OpenContextMenuForFile(node.Entry);
        }
    }

    private void OpenContextMenuForFile(PackageEntry entry)
    {
        _contextMenuEntry = entry;
        _contextMenuFolder = null;
        _contextMenuTargetName = entry.GetFileName();
        NotifyContextMenuChanged();
        IsContextMenuOpen = true;
    }

    private void OpenContextMenuForFolder(VirtualPackageNode folder)
    {
        _contextMenuEntry = null;
        _contextMenuFolder = folder;
        _contextMenuTargetName = folder.Parent is null ? "/" : folder.Name;
        NotifyContextMenuChanged();
        IsContextMenuOpen = true;
    }

    private void NotifyContextMenuChanged()
    {
        OnPropertyChanged(nameof(IsContextMenuFolder));
        OnPropertyChanged(nameof(ContextMenuHeader));
    }

    [RelayCommand]
    private void CloseContextMenu()
    {
        IsContextMenuOpen = false;
    }

    [RelayCommand]
    private void ExportAsIs()
    {
        BeginExport(decompile: false);
    }

    [RelayCommand]
    private void DecompileAndExport()
    {
        BeginExport(decompile: true);
    }

    private void BeginExport(bool decompile)
    {
        if (_package is null
            || _guiContext is null
            || (_contextMenuEntry is null && _contextMenuFolder is null))
        {
            return;
        }

        var entry = _contextMenuEntry;
        var folder = _contextMenuFolder;
        IsContextMenuOpen = false;
        IsSidebarOpen = false;
        _navigation.NavigateTo(new ExportViewModel(_navigation, _package, _guiContext, entry, folder, decompile));
    }

    public string? GetContextMenuCopyName()
    {
        if (_contextMenuEntry is not null)
        {
            return _contextMenuEntry.GetFileName();
        }

        if (_contextMenuFolder is not null)
        {
            return _contextMenuFolder.Parent is null ? "/" : _contextMenuFolder.Name;
        }

        return null;
    }

    public string? GetContextMenuCopyUrl()
    {
        if (_guiContext is null)
        {
            return null;
        }

        var path = _contextMenuEntry?.GetFullPath() ?? _contextMenuFolder?.GetFullPath();
        if (path is null)
        {
            return null;
        }

        if (_contextMenuFolder is not null && path.Length > 0)
        {
            path = $"{path}{Package.DirectorySeparatorChar}";
        }

        return _guiContext.GetLocalEntryLink(path) ?? _guiContext.GetEntryDisplayPath(path);
    }

    [RelayCommand]
    private void SearchInFolder()
    {
        if (_contextMenuFolder is null || !IsPackageLoaded)
        {
            return;
        }

        var folder = _contextMenuFolder;
        IsContextMenuOpen = false;
        IsSidebarOpen = false;
        ExitSearch();
        DisplayFolder(folder);
        _searchScopeFolder = folder;
        NotifySearchScopeChanged();
        SearchQuery = string.Empty;
        IsSearchMode = true;
        StatusMessage = "Ready";
    }

    private void NotifySearchScopeChanged()
    {
        OnPropertyChanged(nameof(SearchPlaceholder));
    }

    public bool HandleBack()
    {
        if (IsContextMenuOpen)
        {
            IsContextMenuOpen = false;
            return true;
        }

        if (!IsSidebarOpen)
        {
            return false;
        }

        IsSidebarOpen = false;
        return true;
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
            var previousContext = _guiContext;

            _package = loaded.Package;
            _virtualRoot = loaded.Root;
            _guiContext = new VrfGuiContext(picked.LocalPath, null, loadSearchPaths: false)
            {
                CurrentPackage = loaded.Package,
            };
            PackageName = picked.DisplayName;
            Summary = $"{loaded.FolderCount} folders, {loaded.FileCount} files, {ByteSizeFormatter.Format(loaded.Root.TotalSize)}";

            _suppressSearchRefresh = true;
            IsSearchMode = false;
            SearchQuery = string.Empty;
            _suppressSearchRefresh = false;
            IsContextMenuOpen = false;
            _contextMenuEntry = null;
            _contextMenuFolder = null;
            _searchScopeFolder = null;
            NotifySearchScopeChanged();
            NotifyContextMenuChanged();

            ResetSidebarTree(loaded.Root);
            DisplayFolder(loaded.Root);
            IsPackageLoaded = true;
            StatusMessage = "Ready";

            if (previousContext is not null)
            {
                previousContext.Dispose();
            }
            else
            {
                previousPackage?.Dispose();
            }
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

    public void OpenTreeNode(PackageTreeNode? node)
    {
        if (node is null)
        {
            return;
        }

        if (node.FolderNode is not null)
        {
            OpenFolder(node.FolderNode);
            IsSidebarOpen = false;
        }
        else if (node.Entry is not null)
        {
            OpenRow(CreateFileRow(node.Entry));
            IsSidebarOpen = false;
        }
    }

    public void ToggleTreeNode(PackageTreeNode? node)
    {
        if (node is null || !node.IsFolder || !node.HasChildren)
        {
            return;
        }

        node.IsExpanded = !node.IsExpanded;
        if (node.IsExpanded)
        {
            EnsureChildren(node);
        }

        RebuildSidebarTree();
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

        ExitSearch();
        DisplayFolder(node);
        StatusMessage = "Ready";
    }

    private void DisplayFolder(VirtualPackageNode node)
    {
        _currentFolder = node;
        var path = GetFolderPath(node);
        CurrentPath = path.Length == 0 ? "/" : path;
        RefreshWorkspace();
        SyncSidebarSelection(node);
    }

    private void RefreshWorkspace()
    {
        Rows.Clear();

        if (_currentFolder is null)
        {
            return;
        }

        if (IsSearchMode && !string.IsNullOrWhiteSpace(SearchQuery))
        {
            AddSearchRows(SearchQuery.Trim());
            return;
        }

        AddFolderRows(_currentFolder);
    }

    private void AddFolderRows(VirtualPackageNode node)
    {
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
            Rows.Add(CreateFileRow(file));
        }
    }

    private void AddSearchRows(string query)
    {
        var searchRoot = _searchScopeFolder ?? _virtualRoot;
        if (searchRoot is null)
        {
            return;
        }

        var matches = new List<(string Path, PackageRow Row)>();
        CollectMatchingFiles(searchRoot, query, matches);

        foreach (var match in matches.OrderBy(static item => item.Path, StringComparer.OrdinalIgnoreCase))
        {
            Rows.Add(match.Row);
        }
    }

    private static void CollectMatchingFiles(
        VirtualPackageNode node,
        string query,
        List<(string Path, PackageRow Row)> matches)
    {
        var path = GetFolderPath(node);
        var location = path.Length == 0 ? "Package root" : path;

        foreach (var file in node.Files)
        {
            var name = file.GetFileName();
            if (!name.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var fullPath = path.Length == 0 ? name : $"{path}{name}";
            matches.Add((fullPath, CreateFileRow(file, location)));
        }

        foreach (var folder in node.Folders.Values)
        {
            CollectMatchingFiles(folder, query, matches);
        }
    }

    private static PackageRow CreateFileRow(PackageEntry file, string? location = null)
    {
        return new PackageRow
        {
            Name = file.GetFileName(),
            Size = file.TotalLength,
            Type = location ?? (string.IsNullOrWhiteSpace(file.TypeName) ? "File" : file.TypeName),
            Entry = file,
        };
    }

    private void ExitSearch()
    {
        if (!IsSearchMode && string.IsNullOrEmpty(SearchQuery))
        {
            return;
        }

        _suppressSearchRefresh = true;
        IsSearchMode = false;
        SearchQuery = string.Empty;
        _searchScopeFolder = null;
        NotifySearchScopeChanged();
        _suppressSearchRefresh = false;
    }

    private void ResetSidebarTree(VirtualPackageNode root)
    {
        _folderTreeNodes.Clear();
        _currentTreeNode = null;
        SidebarNodes.Clear();

        _treeRoot = new PackageTreeNode(root, null, -1);
        _folderTreeNodes[root] = _treeRoot;
        EnsureChildren(_treeRoot);
        RebuildSidebarTree();
    }

    private void EnsureChildren(PackageTreeNode node)
    {
        if (node.Children is not null || node.FolderNode is null)
        {
            return;
        }

        var children = new List<PackageTreeNode>();

        foreach (var folder in node.FolderNode.Folders.Values.OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase))
        {
            var child = new PackageTreeNode(folder, node, node.Depth + 1);
            children.Add(child);
            _folderTreeNodes[folder] = child;
        }

        foreach (var file in node.FolderNode.Files.OrderBy(static item => item.GetFileName(), StringComparer.OrdinalIgnoreCase))
        {
            children.Add(new PackageTreeNode(file, node, node.Depth + 1));
        }

        node.SetChildren(children);
    }

    private void RebuildSidebarTree()
    {
        SidebarNodes.Clear();

        if (_treeRoot is null)
        {
            return;
        }

        AppendVisibleChildren(_treeRoot);
    }

    private void AppendVisibleChildren(PackageTreeNode parent)
    {
        EnsureChildren(parent);

        if (parent.Children is null)
        {
            return;
        }

        foreach (var child in parent.Children)
        {
            SidebarNodes.Add(child);

            if (child.IsFolder && child.IsExpanded)
            {
                AppendVisibleChildren(child);
            }
        }
    }

    private void SyncSidebarSelection(VirtualPackageNode currentFolder)
    {
        if (_treeRoot is null)
        {
            return;
        }

        var expansionChanged = false;
        PackageTreeNode? targetNode = null;

        if (currentFolder.Parent is not null)
        {
            var chain = new List<VirtualPackageNode>();
            for (var node = currentFolder; node is not null && node.Parent is not null; node = node.Parent)
            {
                chain.Add(node);
            }

            chain.Reverse();

            var parentTreeNode = _treeRoot;
            foreach (var folderNode in chain)
            {
                EnsureChildren(parentTreeNode);

                if (!_folderTreeNodes.TryGetValue(folderNode, out var childNode))
                {
                    childNode = parentTreeNode.Children?.FirstOrDefault(
                        candidate => ReferenceEquals(candidate.FolderNode, folderNode));

                    if (childNode is null)
                    {
                        break;
                    }

                    _folderTreeNodes[folderNode] = childNode;
                }

                if (!ReferenceEquals(parentTreeNode, _treeRoot) && !parentTreeNode.IsExpanded)
                {
                    parentTreeNode.IsExpanded = true;
                    expansionChanged = true;
                }

                parentTreeNode = childNode;
                targetNode = childNode;
            }
        }

        if (_currentTreeNode is not null && !ReferenceEquals(_currentTreeNode, targetNode))
        {
            _currentTreeNode.IsCurrent = false;
        }

        _currentTreeNode = targetNode;
        if (targetNode is not null)
        {
            targetNode.IsCurrent = true;
        }

        if (expansionChanged)
        {
            RebuildSidebarTree();
        }
    }

    private static string GetFolderPath(VirtualPackageNode node)
    {
        var path = node.GetFullPath();
        return path.Length == 0 ? string.Empty : $"{path}{Package.DirectorySeparatorChar}";
    }
}
