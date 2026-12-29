using GUI.Types.PackageViewer;
using ValvePak;

namespace S2V.Mobile.Services;

public sealed record LoadedPackage(
    Package Package,
    VirtualPackageNode Root,
    int FolderCount,
    int FileCount);

public static class PackageService
{
    public static LoadedPackage Load(string path)
    {
        var package = Package.Open(path);

        try
        {
            var root = BuildTree(package);
            var (folderCount, fileCount) = CountTree(root);
            return new LoadedPackage(package, root, folderCount, fileCount);
        }
        catch
        {
            package.Dispose();
            throw;
        }
    }

    private static VirtualPackageNode BuildTree(Package package)
    {
        var root = new VirtualPackageNode("root", 0, null);

        if (package.Entries is not null)
        {
            foreach (var fileType in package.Entries)
            {
                foreach (var file in fileType.Value)
                {
                    AddFileNode(root, file);
                }
            }
        }

        foreach (var folder in root.Folders.Values)
        {
            root.TotalSize += folder.TotalSize;
        }

        foreach (var file in root.Files)
        {
            root.TotalSize += file.TotalLength;
        }

        return root;
    }

    private static VirtualPackageNode AddFolderNode(VirtualPackageNode currentNode, string directory, uint size)
    {
        var directorySpan = directory.AsSpan();

        foreach (var subPathRange in directorySpan.Split([Package.DirectorySeparatorChar]))
        {
            var subPath = directorySpan[subPathRange];

            if (subPath.IsEmpty)
            {
                continue;
            }

            if (!currentNode.Folders.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(subPath, out var subNode))
            {
                var subPathString = subPath.ToString();
                subNode = new VirtualPackageNode(subPathString, size, currentNode);
                currentNode.Folders.Add(subPathString, subNode);
            }
            else
            {
                subNode.TotalSize += size;
            }

            currentNode = subNode;
        }

        return currentNode;
    }

    private static VirtualPackageNode AddFileNode(VirtualPackageNode currentNode, PackageEntry file)
    {
        if (!string.IsNullOrWhiteSpace(file.DirectoryName))
        {
            currentNode = AddFolderNode(currentNode, file.DirectoryName, file.TotalLength);
        }

        currentNode.Files.Add(file);
        return currentNode;
    }

    private static (int Folders, int Files) CountTree(VirtualPackageNode root)
    {
        var folders = 0;
        var files = root.Files.Count;

        foreach (var folder in root.Folders.Values)
        {
            folders++;

            var (childFolders, childFiles) = CountTree(folder);
            folders += childFolders;
            files += childFiles;
        }

        return (folders, files);
    }
}
