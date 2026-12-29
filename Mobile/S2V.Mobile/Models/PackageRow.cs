using GUI.Types.PackageViewer;
using S2V.Mobile.Services;
using ValvePak;

namespace S2V.Mobile.Models;

public sealed class PackageRow
{
    public required string Name { get; init; }

    public required long Size { get; init; }

    public required string Type { get; init; }

    public bool IsParent { get; init; }

    public VirtualPackageNode? FolderNode { get; init; }

    public PackageEntry? Entry { get; init; }

    public bool IsFolder => FolderNode is not null;

    public bool IsFile => Entry is not null;

    public string SizeText => ByteSizeFormatter.Format(Size);
}
