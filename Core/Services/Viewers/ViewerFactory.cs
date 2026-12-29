using System.Buffers.Binary;
using System.IO;
using System.Threading.Tasks;
using GUI.Utils;
using ValvePak;

namespace GUI.Types.Viewers;

public static class ViewerFactory
{
    public static async Task<IViewer> CreateAndLoadAsync(VrfGuiContext vrfGuiContext, PackageEntry? entry, ResourceViewMode viewMode)
    {
        await Task.Yield();

        Stream? stream = null;
        Span<byte> magicData = stackalloc byte[6];

        if (entry != null)
        {
            var parentContext = vrfGuiContext.ParentGuiContext;
            if (parentContext?.CurrentPackage == null)
            {
                throw new InvalidDataException("Parent context or package is null");
            }

            stream = parentContext.CurrentPackage.GetMemoryMappedStreamIfPossible(entry);

            if (stream.Length >= magicData.Length)
            {
                stream.ReadExactly(magicData);
                stream.Seek(-magicData.Length, SeekOrigin.Current);
            }
        }
        else
        {
            using var fs = new FileStream(vrfGuiContext.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

            if (fs.Length >= magicData.Length)
            {
                fs.ReadExactly(magicData);
            }
        }

        var magic = BinaryPrimitives.ReadUInt32LittleEndian(magicData);
        var magicResourceVersion = BinaryPrimitives.ReadUInt16LittleEndian(magicData[4..]);

        if (PlatformServices.ExternalViewerFactory is { } externalFactory)
        {
            var externalViewer = await externalFactory.TryCreateAndLoadAsync(vrfGuiContext, entry, viewMode, magic, magicResourceVersion, stream).ConfigureAwait(false);

            if (externalViewer != null)
            {
                return externalViewer;
            }

            if (stream != null)
            {
                stream.Seek(0, SeekOrigin.Begin);
            }
        }

        if (ClosedCaptions.IsAccepted(magic))
        {
            var viewer = new ClosedCaptions(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (ToolsAssetInfo.IsAccepted(magic))
        {
            var viewer = new ToolsAssetInfo(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (FlexSceneFile.IsAccepted(magic))
        {
            var viewer = new FlexSceneFile(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (BinaryKeyValues3.IsAccepted(magic))
        {
            var viewer = new BinaryKeyValues3(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (BinaryKeyValues2.IsAccepted(magic, vrfGuiContext.FileName))
        {
            var viewer = new BinaryKeyValues2(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (BinaryKeyValues1.IsAccepted(magic))
        {
            var viewer = new BinaryKeyValues1(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (GridNavFile.IsAccepted(magic))
        {
            var viewer = new GridNavFile(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }
        else if (SpirvBinary.IsAccepted(magic))
        {
            var viewer = new SpirvBinary(vrfGuiContext);
            await viewer.LoadAsync(stream).ConfigureAwait(false);
            return viewer;
        }

        var byteViewer = new ByteViewer(vrfGuiContext);
        await byteViewer.LoadAsync(stream).ConfigureAwait(false);
        return byteViewer;
    }
}
