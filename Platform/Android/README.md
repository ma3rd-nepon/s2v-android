# Android platform (placeholder)

The Android UI/platform project (`S2V.Android`) is intentionally not created yet. When mobile
development starts, add it here or next to this folder and implement the interfaces from
`Core/Interfaces`:

- `IAppStoragePaths` — app-private settings directory
- `IAppInfo` / `IPlatformEnvironment` — version, build channel, app path
- `ILogSink` — log viewer / logcat / file
- `IAppInteractionService` — dialogs, pickers, progress, output-type/character/hero selection
- `IExternalUrlLauncher` — Custom Tabs / browser for Discord OAuth and links
- `ISteamPathLocator` — optional; mobile imports game files instead of scanning a Steam install
- `IColorPreferencesStore` — preferences-backed last recolor
- `IProcessRunner` — only if a desktop-only `resourcecompiler.exe` auto-build path is exposed
- `IExternalViewerFactory` — UI viewers for packages, resources, images, audio, shaders, graphs
- `IRendererContextFactory` — wraps `RendererContext` from `Rendering`
- `IAudioDevice` (from `Rendering`) — Android AudioTrack/OpenSL ES implementation
- `IHardwareTextureDecoder` (from `Core`) — Android GPU texture decoder (or software fallback)

See `/MIGRATION.md` for packages and the recommended migration order.
