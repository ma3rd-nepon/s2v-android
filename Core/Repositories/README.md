# Repositories

The source desktop application has no database or repository layer. Persistent data is stored in
VDF/JSON files under the platform settings folder, and packages/resources are read through
`ValvePak` and `IFileLoader` implementations.

The platform-neutral file loading interfaces remain in:

- `Services/IO/Loaders/IFileLoader.cs`
- `Services/IO/Loaders/GameFileLoader.cs`
- `Services/Loading/VrfGuiContext.cs`

The settings folder is supplied through `IAppStoragePaths` in `Core/Interfaces`; desktop and future
mobile implementations decide where files live.
