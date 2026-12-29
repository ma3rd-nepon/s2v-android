# ViewModels

The source desktop application has no MVVM/ViewModel layer: its viewers are code-behind controls
and its services/export logic are static classes or plain models. No ViewModel classes were invented
during the migration.

Platform-neutral presentation data that already existed in the source lives in:

- `Models/Viewers/ViewerContent.cs` (`ViewerContent`, `ViewerTab` records)
- `Models/Viewers/HighlightLanguage.cs`
- `Services/Export/CharacterAssets/CharacterExportPreferences.cs` and the exporter option records

Mobile ViewModels belong in the future Android/Desktop UI project and should consume `S2V.Core`
services through the interfaces in `Core/Interfaces`.
