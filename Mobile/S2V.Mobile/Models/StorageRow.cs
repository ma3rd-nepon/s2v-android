using S2V.Mobile.Services;

namespace S2V.Mobile.Models;

public sealed class StorageRow
{
    public required string Name { get; init; }

    public required string FullPath { get; init; }

    public bool IsFolder { get; init; }

    public bool IsParent { get; init; }

    public string Type { get; init; } = "Folder";

    public long Size { get; init; }

    public bool IsFile => !IsFolder;

    public string SizeText => IsFile ? ByteSizeFormatter.Format(Size) : string.Empty;
}
