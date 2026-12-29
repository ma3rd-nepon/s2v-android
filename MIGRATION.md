# Миграция S2V на мобильные платформы

## 1. Границы и источник истины

- Исходный десктопный код находится в `BS2V-source-code/` и **не изменялся**: файлы только читались и
  копировались. В `BS2V-source-code/` не создавались `bin/`, `obj/` и другие артефакты сборки.
- Миграция выполнена в новые каталоги в корне репозитория.
- Целевой TFM — `net11.0`, как в исходнике (`Directory.Build.props`, `global.json` → SDK `11.0.100`).
  Avalonia в исходнике — `12.1.3`.

### Установка зависимостей

В текущем окружении не было .NET SDK. Установлен SDK `11.0.100`:

- `%USERPROFILE%\.dotnet\dotnet.exe` (постоянная пользовательская копия);
- `%TEMP%\opencode\dotnet\dotnet.exe` (рабочая копия сессии).

Системный `dotnet` из `C:\Program Files\dotnet` не обновлялся (нет прав администратора), поэтому
для сборки используйте явный путь:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" build Core\S2V.Core.csproj -c Debug
& "$env:USERPROFILE\.dotnet\dotnet.exe" build S2V.slnx -c Debug
```

Если добавить `%USERPROFILE%\.dotnet` в начало `PATH` (или установить SDK 11 глобально), будет
работать обычный `dotnet build`.

## 2. Новая структура

```text
S2V.slnx
Directory.Build.props
global.json
Core/
  S2V.Core.csproj                 class library, net11.0, AssemblyName=ValveResourceFormat
  AssemblyInfo.cs
  GlobalUsings.cs
  Interfaces/                     платформенные абстракции и UI-нейтральные контракты
  Models/
    Resource/                     из ValveResourceFormat/Resource
    Animation/                    из ValveResourceFormat/Animation
    Graphs/                       из ValveResourceFormat/Graphs
    NavMesh/                      из ValveResourceFormat/NavMesh
    Particles/                    из ValveResourceFormat/Particles
    ClosedCaptions/, FlexSceneFile/, MapFormats/, ToolsAssetInfo/, ValveFont/
    Viewers/                      ViewerContent, ViewerTab, HighlightLanguage
  Services/
    IO/                           парсинг/экспорт/загрузчики из ValveResourceFormat/IO
    CompiledShader/               из ValveResourceFormat/CompiledShader
    Serialization/                из ValveResourceFormat/Serialization
    TextureDecoders/              из ValveResourceFormat/TextureDecoders
    Extraction/VmdlExtractor/     из CustomVmdlExtractor/VmdlExtractor (4 .cs)
    App/                          Settings, UpdateChecker, InstalledSteamGames
    Loading/                      VrfGuiContext
    Export/                       PackageExporter, ExportFile, CustomVmdl/Vmat, CubemapCrossLayout...
    Export/CharacterAssets/       экспорт персонажей Dota 2 / Deadlock + watermark.png + LICENSE.md
    Viewers/                      ViewerFactory и UI-нейтральные viewer'ы (BinaryKV*, ByteViewer...)
    PackageViewer/                NavigationHistory, PackageRecovery, VirtualPackageNode, IBetterBaseItem
    Audio/                        AudioPlayer, MsAdpcmWaveStream (декодирование WAV/MP3/ADPCM)
    PlatformServices.cs           установка платформенных реализаций
  Utilities/
    ValveResourceFormatUtils/     из ValveResourceFormat/Utils
    Compression/                  из ValveResourceFormat/Compression
    Logging/                      Log, GuiLoggerAdapter, ErrorReport (без UI)
    Formatting/                   HumanReadableByteSizeFormatter, ProgressFormat
    Regexes.cs, UntrustedSvg.cs
  ViewModels/README.md            MVVM-ViewModel'ей в исходнике не было
  Repositories/README.md          БД/репозиториев в исходнике не было
Rendering/
  S2V.Rendering.csproj            class library, net11.0, AssemblyName=Renderer
  Renderer/, Audio/, Editor/, Particles/, Decals/, Utils/
  Resources/, Shaders/ (442 .slang)
Build/
  SourceGenerators/               Roslyn-генераторы (netstandard2.0)
  ValveResourceFormat.snk
Platform/
  Desktop/                        desktop-реализации абстракций + OpenAL + GLTextureDecoder
  Android/README.md               чек-лист для будущего Android-проекта (проект пока не создан)
Desktop/
  S2V.Desktop.csproj              заглушка точки входа
  Program.cs
```

`Core/S2V.Core.csproj` содержит 1143 `.cs` (из них 1065 из `ValveResourceFormat`, 4 из
`VmdlExtractor`, 57 перенесённых/адаптированных функциональных файлов из `GUI/`, 2 аудиофайла из
`GUI.Avalonia`, 12 новых интерфейсов, `PlatformServices`, `ProgressFormat` и `GlobalUsings`).
`Rendering` содержит 425 `.cs` и 442 `.slang`.

### Что перенесено

- **ValveResourceFormat целиком** (1065 `.cs`): модели ресурсов, парсеры, декомпиляторы, экспортеры
  (GLTF, текстуры, материалы, модели, карты, партиклы, шейдеры, графы, навигация, cloth, FGD, Hammer),
  VPK-загрузчики, утилиты, source-генерируемые типы.
- **Renderer целиком** (425 `.cs`, шейдеры, ресурсы): OpenGL-рендерер, сцены, материалы, частицы,
  аудио-микшер, редакторские хелперы.
- **VmdlExtractor** (4 основных `.cs`): `CustomModelExporter`, `CustomModelExportOptions`,
  `CustomModelExportFailure`, `CustomModelExportResult`, `FolderFileLoader`, пайплайн `Program`,
  `BlockTransplant`. Диагностические проекты `Diag/*` не переносились.
- **Функциональные файлы из `GUI/`**, которые компилировались в Avalonia:
  - `ViewerContent`, `HighlightLanguage`, `ViewerFactory`, `BinaryKeyValues1/2/3`, `ByteViewer`,
    `ClosedCaptions`, `FlexSceneFile`, `GridNavFile`, `SpirvBinary`, `ToolsAssetInfo`;
  - `ExportData`, `ExportFile`, `PackageExporter`, `ContextMenuSelection` (без WinForms partial),
    `CubemapCrossLayout`, `CustomVmatExporter`, `CustomVmdlExporter`;
  - все 24 файла `CharacterAssets` (Dota 2 hero export, Deadlock hero export, ItemsGameCatalog,
    CharacterDependencyCollector, ModelDocEditor, ItemsGameEditor, реколор, watermark, предпочтения)
    + `watermark.png`, `LICENSE.md`;
  - `NavigationHistory`, `PackageRecovery`, `VirtualPackageNode`, `IBetterBaseItem`;
  - `Settings`, `VrfGuiContext`, `UpdateChecker`, `InstalledSteamGames`, `Log`, `GuiLoggerAdapter`,
    `HumanReadableByteSizeFormatter`, `Regexes`, `UntrustedSvg`, `ErrorReport` (переписан на
    UI-нейтральный запрос к платформе).
- **Аудиодекодеры из `GUI.Avalonia`**: `AudioPlayer`, `MsAdpcmWaveStream` (Core), а также
  `OpenALAudioDevice`/`OpenALOutput` и `GLTextureDecoder` + `GLFWSurface` (Platform/Desktop).
- **`Misc/SourceGenerators`** (4 `.cs`) — вынесены в `Build/SourceGenerators`.

### Изменения в перенесённом коде (только развязка с UI/платформой)

Поведение и имена классов/методов сохранены; изменены только точки обращения к платформе/UI:

- `GameFolderLocator`: поиск Steam-каталога идёт через `ISteamPathLocator`; Windows-registry и
  Linux/macOS-пути перенесены в `Platform/Desktop/DesktopSteamPathLocator.cs`.
- `Settings.SettingsFolder`: путь берётся из `IAppStoragePaths`; `Program.ProductVersion`/
  `BuildChannel` заменены на `IAppInfo`; `Automation` — на `IPlatformEnvironment`.
- `Log`: пишет в `ILogSink` (fallback — консоль), без `ConsoleTab`/`AutomationLog`.
- `ErrorReport`: формирует отчёт и передаёт `ErrorDialogRequest` через `IAppInteractionService`.
- `VrfGuiContext`: `RendererContext` заменён на `IRendererContext`/`IRendererContextFactory` из
  Core; `GLPostLoadAction` больше не ссылается на Avalonia/WinForms `GLBaseControl`.
- `VmatTextureRecolorer`: реестр Windows заменён на `IColorPreferencesStore`.
- `WatermarkUnlock`: открытие браузера — через `IExternalUrlLauncher`; версия — через `IAppInfo`;
  путь сессии — через `SettingsFolder`. Loopback `HttpListener` OAuth пока остаётся в Core
  (BCL), для Android при необходимости его стоит заменить платформенным OAuth-сервисом.
- `VmdlExtractor.Program.AutoBuildAndPatch`: `Process.Start` заменён на `IProcessRunner`.
- Экспортеры (`PackageExporter`, `ExportFile`, `CustomVmdlExporter`, `CustomVmatExporter`,
  `CharacterAssetsExporter`, `DeadlockHeroExporter`): диалоги/прогресс/выбор типов/персонажей —
  через `IAppInteractionService` и `IProgressDialog`; WinForms/Avalonia-типы (`Form`, `DialogResult`,
  `GenericProgressForm`, `CustomVmdlExtractProgressForm`, `CharacterSelectForm`, `AppMessageDialogs`,
  `AppFileDialogs`) из Core удалены.
- `ViewerFactory`: UI-зависимые viewer'ы (PackageViewer, Resource, CompiledShader, Image, Audio,
  NavView, NavSpaceView, TextKeyValues3) подключаются через `IExternalViewerFactory`; ядро
  обрабатывает только UI-нейтральные форматы.
- `VirtualPackageNode.CreatedNode`: тип заменён с WinForms `BetterTreeNode` на `object?` (UI-узел
  назначает фронтенд).
- `Settings.PackageGridSize`: ограничение 0..4 сохранено без ссылки на UI-enum `ThumbnailSizes`.
- `CharacterAssets`-типы, нужные публичному контракту диалогов, стали `public`; поведение не менялось.
- `System.Drawing.Color` используется только как `global using Color = System.Drawing.Color;`
  (кросс-платформенный примитив из `System.Drawing.Primitives`); `using System.Drawing` в Core нет.

## 3. Что осознанно осталось на десктопе / не переносилось

### `GUI.Avalonia` (Avalonia UI)

- Корень: `App.axaml`, `App.axaml.cs`, `Styles.axaml`, `MainWindow.cs`, `Program.cs`,
  `AssemblyInfo.cs`, `GlobalUsings.cs`.
- `Forms/` (17): `AboutWindow`, `CharacterSelectForm*`, `ColorPickerDialog`,
  `CustomVmdlExtractOptionsForm`, `CustomVmdlExtractProgressForm`, `DeadlockHeroSelectForm`,
  `EntityInfoWindow`, `ExtractOutputTypesForm`, `GenericProgressForm`, `SearchWindow`,
  `SvgExportForm`, `VpcfCompilerWindow`, `VtexCompilerWindow`.
- `Controls/` (29): `AudioPlaybackPanel`, `ChoreoViewer`, `CodeTextBox`, `ConsoleView`,
  `DeferredContent`, `DocumentTab`, `EntityInfoControl`, `EntityViewer`, `ExplorerControl`,
  `GLViewerGroupedSectionControl`, `GLViewport`, `GraphControls`, `GroupBox`, `HexViewer`,
  `IPreviewHost`, `LoadingFile`, `MainBottomPanel`, `MainTabs`, `OwningDecorator`, `RendererControl`,
  `RepeatedBlocksViewer`, `SavedCameraPositionsControl`, `SearchableComboBox`, `SettingsControl*`,
  `SidebarControls`, `ThemedContextMenuStrip`, `ViewerContentPresenter`, `WelcomeControl`.
- `Compat/WinForms/` (8): совместимые шимы `Control`, `DialogResult`, `Image`, `Keys`,
  `ListControls`, `Panel`, `TabControls`, `ToolStrip`.
- `Types/PackageViewer/` (4): `BetterTreeNode`, `PackageListView`, `PackageViewer`, `ThumbnailSizes`.
- `Types/Viewers/` (10): `Audio`, `CompiledShader`, `Image`, `ImageVector`, `IViewer` (Avalonia),
  `NavSpaceView`, `NavView`, `Resource`, `SingleAssetInfo`, `TextKeyValues3`.
- `Types/GLViewers/` (9 UI/GL-хостов): `GLBaseControl`, `GLGraphViewer`, `GLMaterialViewer`,
  `GLModelViewer.AnimGraph`, `GLParticleViewer`, `GLTextureViewer`, `GLWorldViewer`,
  `RenderLoopThread`, `ShaderHotReload`. (`GLTextureDecoder`/`GLFWSurface` перенесены в
  `Platform/Desktop/GL`.)
- `Utils/` (16): `AppClipboard`, `AppFileDialogs`, `AppIcons`, `AppMessageDialogs`, `ConsoleTab`,
  `CursorWarp`, `DispatcherHelpers`, `ErrorDialog`, `FileAssociation`, `KeyMapping`, `Themer*`,
  `TypeAheadSearch`, `UpdateInstaller`, `ActionCommand`, `ErrorReport`-UI.
- `Automation/` (3 заглушки автоматизации).
- UI-строки/ресурсы/иконки, `*.axaml`, `*.xaml`.

### `GUI/` (легаси WinForms)

Не переносились: `Program.cs`, `MainForm*`, `Forms/**`, `Controls/**`, `Automation/**` (MCP-сервер),
`Icons/**`, WinForms-версии `Types/GLViewers`, `Types/Graphs`, `Types/PackageViewer`,
`Types/Viewers`, `Types/Audio/NAudioDevice`, `Utils`-UI/платформенные обёртки (`Themer*`,
`AppIcons`, `AppFileDialogs`, `AppMessageDialogs`, `AppClipboard`, `ConsoleTab`, `ErrorReport`,
`KeybindingRegistry`, `AppInstaller`, `UpdateInstaller`, `ExecutableSwap`, `IPC`, `CodeHotReload`,
`SkiaSharpExtensions` и др.), `*.Designer.cs`, `*.resx`, `NativeMethods.txt`, `BannedSymbols.txt`.

Также не переносились как не входящие в мобильное приложение: `CLI/`, `Tests/`, `Misc/*`
(`VrfFgdParser`, `RenderTest`, `SchemaConverter`, `ShaderValidator`, `FontMsdfGen`,
`MurmurHashMatcher`, `ShaderCatalog`), `docs/`, `.github/`, `CustomVmdlExtractor/.../Diag/*`.
`UpdateInstaller`/`FileAssociation`/`AppInstaller` остаются десктопными платформенными сервисами
(через стор/интенты на Android их заменяют отдельно).

## 4. Платформенные абстракции (`Core/Interfaces`)

| Интерфейс | Назначение | Desktop-реализация |
|---|---|---|
| `IAppInfo` | версия/канал сборки | `DesktopAppInfo` |
| `IPlatformEnvironment` | automation, GPU-строка для отчёта, путь приложения | `DesktopEnvironment` |
| `IAppStoragePaths` | папка настроек/данных | `DesktopStoragePaths` |
| `ILogSink` | приём логов | `ConsoleLogSink` |
| `ISteamPathLocator` | поиск Steam root | `DesktopSteamPathLocator` |
| `IColorPreferencesStore` | последний цвет VMAT | `RegistryColorPreferencesStore` |
| `IProcessRunner` | запуск `resourcecompiler.exe` | `DesktopProcessRunner` |
| `IExternalUrlLauncher` | открытие URL/браузера OAuth | `DesktopExternalUrlLauncher` |
| `IRendererContextFactory` / `IRendererContext` | создание/жизненный цикл `RendererContext` | `DesktopRendererContextFactory` |
| `IAppInteractionService` | сообщения, файловые диалоги, прогресс, выбор форматов/персонажей/героев, ошибки, буфер обмена | `DesktopInteractionService` (заглушка) |
| `IProgressDialog` | модальный прогресс/лог экспорта | `HeadlessProgressDialog` (заглушка) |
| `IViewer` (namespace `GUI.Types.Viewers`) | UI-нейтральный loaded viewer | core-viewer'ы + внешняя фабрика |
| `IExternalViewerFactory` | UI-viewer'ы для пакетов/ресурсов/картинок/аудио/графов | подключает будущий Avalonia/mobile UI |
| `IAudioDevice` (Rendering) | вывод звука | `OpenALAudioDevice` (Platform/Desktop) |
| `IHardwareTextureDecoder` (Core) | GPU-декодирование текстур | `GLTextureDecoder` (Platform/Desktop) |
| `IFileLoader` (Core) | чтение файлов/VPK | `GameFileLoader`, `FolderFileLoader`, `UncachedFileLoader` |

`PlatformServices` в `Core/Services/PlatformServices.cs` — точка установки реализаций из
`DesktopPlatform.Initialize()`. Для Android нужно собрать аналогичный `AndroidPlatform.Initialize()`.

### Что обязательно реализовать на Android

1. `IAppStoragePaths` → app-private files/cache dir (`Context.FilesDir`), настройки и сессии.
2. `IAppInfo`, `IPlatformEnvironment` → версия APK/Assembly, канал, путь bundle.
3. `ILogSink` → logcat/файл/внутренний журнал.
4. `IAppInteractionService` + `IProgressDialog` → Compose/Avalonia Android UI: диалоги, SAF picker,
   прогресс, выбор форматов, выбор персонажа Dota/Deadlock, буфер обмена, окно ошибок.
5. `IExternalUrlLauncher` → Android Custom Tabs/Browser; для Discord OAuth — deep link/App Link
   вместо (или в дополнение к) loopback `HttpListener`.
6. `IExternalViewerFactory` → мобильные viewer'ы (package, resource, texture/image, audio, shader,
   graphs); core-viewer'ы уже дают `ViewerContent`.
7. `IRendererContextFactory` → `RendererContext` из `Rendering`; для рендера нужен Android GL/EGL
   контекст и адаптация OpenGL-вызовов (см. риски).
8. `IAudioDevice` → AudioTrack/OpenSL ES/AAudio; декодирование WAV/MP3/ADPCM уже в Core.
9. `IHardwareTextureDecoder` → GPU-декодер Android или программный fallback.
10. `ISteamPathLocator`/`IColorPreferencesStore`/`IProcessRunner` — по необходимости:
    на мобильном Steam-реестра нет (импорт файлов через SAF), цвета — SharedPreferences,
    `resourcecompiler.exe` auto-build недоступен (нужен только desktop).
11. `IPermissionsService` (пока нет в коде) — для SAF/уведомлений/хранилища на этапе Android.

## 5. Добавленные NuGet-пакеты

### `Core/S2V.Core.csproj`

| Пакет | Версия | Зачем |
|---|---|---|
| `K4os.Compression.LZ4` | 1.3.8 | LZ4-блоки ресурсов |
| `Microsoft.Extensions.Logging` | 10.0.11 | логирование в VRF/Renderer и Core |
| `NAudio.Core` | 3.1.0 | WAV/ADPCM-аудио (`AudioPlayer`, `MsAdpcmWaveStream`) |
| `NLayer` | 3.0.1 | MP3-декодер |
| `NLayer.NAudioSupport` | 3.0.1 | интеграция NLayer с NAudio |
| `SharpGLTF.Core` | 1.0.7 | экспорт glTF/GLB |
| `Svg.Skia` | 5.2.3 | безопасные параметры SVG (`UntrustedSvg`) |
| `SkiaSharp` | 4.156.1 | декодирование/кодирование изображений и текстур |
| `System.IO.Hashing` | `$(BundledNETCoreAppPackageVersion)` | хеши (XxHash и др.) |
| `System.Numerics.Tensors` | `$(BundledNETCoreAppPackageVersion)` | tensor-математика |
| `TinyBCSharp` | 0.1.2 | декодирование BCn-текстур |
| `ValveKeyValue` | 0.80.0.542 | VDF/KV1/KV3 |
| `ValvePak` | 7.2.0.221 | VPK |
| `Vortice.SpirvCross` | 1.6.0 | декомпиляция SPIR-V |
| `KeyValues2` | 2.0.0-rc3 | формат KV2 |

`SkiaSharp.NativeAssets.Linux.NoDependencies` **не** добавлен в Core (он Linux-specific).
`Microsoft.CodeAnalysis.BannedApiAnalyzers` из исходного `Directory.Build.props` в новый
`Directory.Build.props` не переносился (анализаторы отключены для ускорения миграции).

### `Rendering/S2V.Rendering.csproj`

| Пакет | Версия | Зачем |
|---|---|---|
| `NLayer` | 3.0.1 | MP3-декодер сценового аудио |
| `OpenTK.Graphics` | 4.9.4 | OpenGL-бэкенд рендерера |
| `System.Numerics.Tensors` | `$(BundledNETCoreAppPackageVersion)` | математика частиц/анимаций |

### `Build/SourceGenerators/SourceGenerators.csproj`

| Пакет | Версия | Зачем |
|---|---|---|
| `Microsoft.CodeAnalysis.CSharp` | 4.14.0 (`PrivateAssets=all`) | Roslyn-генераторы (`KV3TransferGenerator`, `EntityInputGenerator`, `GraphNodeRegistrationGenerator`) |

### `Platform/Desktop/S2V.Platform.Desktop.csproj`

| Пакет | Версия | Зачем |
|---|---|---|
| `OpenTK` | 4.9.4 | GLFW-окно/контекст для `GLTextureDecoder` |
| `Silk.NET.OpenAL` | 2.23.0 | OpenAL-вывод звука |
| `Silk.NET.OpenAL.Soft.Native` | 1.23.1 | нативная OpenAL Soft для desktop |
| `SkiaSharp` | 4.156.1 | Skia-типы в `GLTextureDecoder` |
| `SkiaSharp.NativeAssets.Linux.NoDependencies` | 4.156.1 | Linux-native Skia для desktop (перенесено из VRF) |

### Пакеты для будущего Android/iOS (пока не добавлены)

- `Avalonia.Android` (версия, совместимая с Avalonia 12.1.3), при необходимости `Avalonia.iOS`;
- `SkiaSharp.NativeAssets.Android` (вместо Linux-ассетов);
- Android audio backend под `IAudioDevice` (AudioTrack/OpenSL ES/AAudio) или подходящий пакет;
- биндинги OpenGL ES/EGL/GLES-контекста под `Rendering` (вместо desktop OpenGL/GLFW);
- `Microsoft.Extensions.Logging` / `ValveKeyValue` / `ValvePak` и остальные Core-пакеты придут
  транзитивно через `S2V.Core`;
- при необходимости AndroidX/SAF/WebView/Custom Tabs для файловых picker'ов и OAuth.

## 6. Проверка сборки

Сборка Debug выполнена SDK `11.0.100`:

- `dotnet build Core\S2V.Core.csproj -c Debug` — **успешно, 0 ошибок, 0 предупреждений**;
- `dotnet build Rendering\S2V.Rendering.csproj -c Debug` — **успешно, 0 ошибок, 0 предупреждений**;
- `dotnet build S2V.slnx -c Debug` — **успешно, 0 ошибок, 0 предупреждений**;
- `Desktop\S2V.Desktop.exe` — заглушка точки входа, печатает сообщение и завершается.

В `Core` нет `using` для Avalonia, `System.Windows`, `System.Windows.Forms`, `System.Drawing`
(кроме алиаса `Color`), `Microsoft.Win32`, Win32, OpenTK, GLFW, Silk.NET. Проверено поиском по
`Core/**/*.cs` (без `obj/bin`):

```powershell
rg -n "using (Avalonia|System\.Windows|System\.Drawing|Microsoft\.Win32|System\.Win32|OpenTK|GLFW|Silk\.NET)" Core -g "*.cs" -g "!**/obj/**" -g "!**/bin/**"
```

## 7. Ограничения, риски и следующие шаги

1. **Renderer остаётся платформенно-зависимым**: `Rendering` использует `OpenTK.Graphics` (desktop
   OpenGL) и GLFW только через `Platform/Desktop`. Для Android нужен OpenGL ES/EGL-контекст и,
   вероятно, адаптер GL-вызовов/шейдеров; нельзя просто подключить `Rendering.dll` к Android без
   проверки GLES-совместимости.
2. **Avalonia UI не переносилась**: мобильный UI нужно писать заново (Avalonia Android или
   нативный), используя `Core` как источник данных и сервисов.
3. **Диалоги/прогресс в Core абстрагированы**, но `DesktopInteractionService` — заглушка: для
   реального desktop-приложения и мобильного UI нужно реализовать `IAppInteractionService` и
   `IProgressDialog` (форматы, выбор персонажа, папки, ошибки, буфер обмена).
4. **OAuth Discord** (`WatermarkUnlock`) использует `HttpListener` + браузер; на Android
   `HttpListener`/loopback может быть недоступен — предпочтительно вынести callback в
   платформенный OAuth/deep-link сервис. Логика проверки whitelist/сессий уже в Core.
5. **Auto-build `resourcecompiler.exe`** работает только через `IProcessRunner` и имеет смысл
   только на Windows Desktop; на Android этот шаг нужно отключить или явно сообщать пользователю.
6. **Лицензия CharacterAssets**: `Core/Services/Export/CharacterAssets/LICENSE.md` и
   `watermark.png` перенесены; условия дополнительной лицензии и watermark необходимо сохранять.
   `ExportWatermark` и `WatermarkUnlock` оставлены в Core.
7. **Обновления приложения** (`UpdateChecker` перенесён в Core, `UpdateInstaller`/`FileAssociation`/
   `AppInstaller` — нет): на Android обновления идут через магазин/APK-установщик; для desktop
   нужно вернуть/реализовать `IUpdateInstaller` в `Platform/Desktop`.
8. **`ViewerFactory`**: UI-viewer'ы (package/resource/texture/audio/graphs) остались на десктопе;
   мобильный UI должен зарегистрировать `IExternalViewerFactory` или создать свои viewer'ы на
   основе `ViewerContent` (уже в Core).
9. **Тесты** из `Tests/` не переносились (TUnit-проект остался в исходнике); при желании можно
   добавить отдельный `Tests`-проект, ссылающийся на `Core`.
10. **SDK 11.0.100** установлен в `%USERPROFILE%\.dotnet`; системный `dotnet` в `PATH` пока
    остаётся старым (9.0.16 host без SDK). Установите SDK 11 глобально или используйте явный путь
    из раздела 1.
