using GUI.Types.PackageViewer;

namespace S2V.Mobile.Models;

public sealed class PackageFolderNode
{
    public PackageFolderNode(VirtualPackageNode node)
    {
        Node = node;
        Name = node.Name;
        FullPath = node.Parent is null ? "/" : $"/{node.GetFullPath()}";
        Children = node.Folders.Values
            .OrderBy(static folder => folder.Name, StringComparer.OrdinalIgnoreCase)
            .Select(static folder => new PackageFolderNode(folder))
            .ToList();
    }

    public VirtualPackageNode Node { get; }

    public string Name { get; }

    public string FullPath { get; }

    public IReadOnlyList<PackageFolderNode> Children { get; }
}
