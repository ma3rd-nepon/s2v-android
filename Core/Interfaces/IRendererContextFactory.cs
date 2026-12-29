using GUI.Utils;
using Microsoft.Extensions.Logging;

namespace S2V.Core.Interfaces;

/// <summary>Lifecycle surface of a renderer context owned by a <see cref="VrfGuiContext"/>.</summary>
public interface IRendererContext : IDisposable
{
    void CancelLoading();

    bool WaitForLoadingToStop();
}

/// <summary>Creates renderer contexts without making the core library depend on the graphics engine.</summary>
public interface IRendererContextFactory
{
    IRendererContext Create(VrfGuiContext context, ILogger logger);
}
