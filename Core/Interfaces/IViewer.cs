using System.IO;
using System.Threading.Tasks;
using GUI.Utils;
using ValvePak;

namespace GUI.Types.Viewers;

public enum ResourceViewMode
{
    Default,
    ViewerOnly,
    ResourceBlocksOnly,
}

/// <summary>
/// UI-neutral contract for a loaded viewer. Rendering of <see cref="ViewerContent"/> belongs to the front end.
/// </summary>
public interface IViewer : IDisposable
{
    Task LoadAsync(Stream? stream);

    ViewerContent? GetContent() => null;

    void NotifyVisible() { }
}

/// <summary>
/// Lets the platform front end supply viewers that require its graphics/UI stack (packages, compiled
/// resources, images, audio, shaders and graphs). It is called before the core viewers; the returned
/// viewer owns any stream reads it performs.
/// </summary>
public interface IExternalViewerFactory
{
    Task<IViewer?> TryCreateAndLoadAsync(
        VrfGuiContext context,
        PackageEntry? entry,
        ResourceViewMode viewMode,
        uint magic,
        ushort magicResourceVersion,
        Stream? stream);
}
