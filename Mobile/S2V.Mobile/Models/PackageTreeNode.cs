using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using GUI.Types.PackageViewer;
using S2V.Mobile.Services;
using ValvePak;

namespace S2V.Mobile.Models;

public sealed class PackageTreeNode : ObservableObject
{
    private bool _isExpanded;
    private bool _isCurrent;

    public PackageTreeNode(VirtualPackageNode folderNode, PackageTreeNode? parent, int depth)
    {
        FolderNode = folderNode;
        Parent = parent;
        Depth = depth;
        Name = folderNode.Name;
        IsFolder = true;
        HasChildren = folderNode.Folders.Count > 0 || folderNode.Files.Count > 0;
        Size = folderNode.TotalSize;
    }

    public PackageTreeNode(PackageEntry entry, PackageTreeNode? parent, int depth)
    {
        Entry = entry;
        Parent = parent;
        Depth = depth;
        Name = entry.GetFileName();
        IsFolder = false;
        HasChildren = false;
        Size = entry.TotalLength;
    }

    public VirtualPackageNode? FolderNode { get; }

    public PackageEntry? Entry { get; }

    public PackageTreeNode? Parent { get; }

    public string Name { get; }

    public bool IsFolder { get; }

    public bool IsFile => !IsFolder;

    public bool HasChildren { get; }

    public int Depth { get; }

    public long Size { get; }

    public string SizeText => IsFile ? ByteSizeFormatter.Format(Size) : string.Empty;

    public Thickness Indent => new(Depth * 18, 0, 0, 0);

    public string ArrowGlyph => IsExpanded ? "▾" : "▸";

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (SetProperty(ref _isExpanded, value))
            {
                OnPropertyChanged(nameof(ArrowGlyph));
            }
        }
    }

    public bool IsCurrent
    {
        get => _isCurrent;
        set => SetProperty(ref _isCurrent, value);
    }

    public IReadOnlyList<PackageTreeNode>? Children { get; private set; }

    public void SetChildren(List<PackageTreeNode> children)
    {
        Children = children;
    }
}
