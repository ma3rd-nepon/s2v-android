using GUI.Utils;
using Microsoft.Extensions.Logging;
using S2V.Core.Interfaces;
using ValveResourceFormat.Renderer;

namespace S2V.Platform.Desktop;

/// <summary>Creates the desktop OpenGL renderer context with the values from the shared settings.</summary>
public sealed class DesktopRendererContextFactory : IRendererContextFactory
{
    public IRendererContext Create(VrfGuiContext context, ILogger logger)
    {
        return new RendererContext(context, logger)
        {
            FieldOfView = Settings.Config.FieldOfView,
            ViewmodelFieldOfView = Settings.Config.ViewmodelFieldOfView,
            MaxTextureSize = Settings.Config.MaxTextureSize,
        };
    }
}
