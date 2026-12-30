# Changelog

## [Unreleased] — 2026-12-30

### Добавлено
- **Мобильный сервис экспорта (`Core/Services/Export/MobileExportService.cs`, `PackageExporter.ExecuteMobileAsync`):**
  - экспорт без платформенных диалогов: выбор папки назначения и форматов выполняет мобильный UI;
  - прогресс передаётся через `IProgress<T>`, отмена — через `CancellationToken`;
  - headless-адаптер прогресса `MobileExportProgressDialog`;
  - расчёт вариантов формата для `Export as is` и `Decompile & export` по типам файлов;
  - для типов без выбора формата возвращается фиксированный текст формата;
  - добавлена поддержка пропуска типа файла (`Do not export`) через `null`-формат.
- **Экран экспорта (`ExportView`, `ExportViewModel`):**
  - отдельный экран с навигацией из Package Browser;
  - кнопка `Cancel export` — отменяет текущий экспорт и возвращает на предыдущий экран, работает и по системной кнопке «Назад»;
  - виджет хранилища устройства в стиле браузера VPK: путь, папки, файлы, переход по папкам; на Android стартует с `/storage/emulated/0/`;
  - зона настроек экспорта:
    - для одиночного файла в одной строке показываются имя файла, его размер и выбор формата или текст фиксированного формата;
    - для папки выводится отдельная строка на каждый тип файлов с количеством файлов и типом;
    - выпадающий список формата для файлов с несколькими вариантами;
    - простой текст формата для файлов без выбора формата (в том числе `.*_c` при `Export as is`);
    - пункт `Do not export` в выпадающем списке форматов; файлы выбранного типа не экспортируются, а при выборе `Do not export` для всех доступных форматов кнопка экспорта отключается;
  - прогресс-бар, текст прогресса, статус завершения/ошибки и кнопка запуска экспорта.
- **Контекстное меню долгого нажатия в дереве и рабочей области VPK:**
  - долгое нажатие (~500 мс с допуском на смещение 24 px);
  - после долгого нажатия обычный tap подавляется; короткое нажатие на папку по-прежнему открывает её, файл пока не открывается;
  - меню открывается в точке нажатия с ограничением по границам экрана (позиционирование через `TranslateTransform`);
  - пункты: `Export as is`, `Decompile & export`, `Copy name`, `Copy URL`, `Search in folder` (только для папок);
  - в заголовке меню выводится имя элемента и его тип: `name • File` / `name • Folder`;
  - `Export as is` / `Decompile & export` открывают экран экспорта для выбранного файла или папки;
  - `Copy name` / `Copy URL` копируют имя и `vpk:`-ссылку в буфер обмена;
  - `Search in folder` включает поиск с ограничением выбранной папкой.
- **Доступ к файловой системе Android:**
  - добавлен запрос доступа к хранилищу при открытии экрана экспорта и перед экспортом (`EnsureStorageAccessAsync`);
  - для Android 11+ открывается системный экран «Доступ ко всем файлам» (`MANAGE_EXTERNAL_STORAGE`);
  - для Android 10 и ниже запрашиваются runtime-разрешения на чтение/запись;
  - разрешения добавлены в `AndroidManifest.xml`, `WRITE_EXTERNAL_STORAGE` расширен до Android 10 (`maxSdkVersion=29`).
- **Splash-экран Android (`SplashActivity`):**
  - логотип приложения по центру;
  - строка с текущей версией приложения в правом нижнем углу;
  - стиль `S2VTheme.Splash` и запуск `MainActivity` после splash-экрана.
- Версия приложения изменена с `0.1.0` на `0.2.0`.

### Изменено
- **Боковая панель Package Browser:**
  - после раздела `VPK` добавлены раскрывающийся раздел `Explorer`, кнопки `Settings` и `About` (без логики);
  - добавлен раскрывающийся раздел `Tree View`, в который перенесено дерево папок и файлов открытого VPK;
  - дерево сохраняет синхронизацию с рабочей областью и скрывается/показывается через `Tree View`.
- **PackageViewModel:**
  - добавлено состояние разделов `Explorer` и `Tree View`;
  - добавлено состояние и команды контекстного меню, копирование имени/URL, поиск по папке;
  - сохранение локального пути VPK и создание/обновление `VrfGuiContext` для экспорта и ссылок;
  - добавлены `INavigationService` и переход на экран экспорта;
  - рабочая область переведена на `Tapped` для корректного подавления tap после долгого нажатия.
- **Android-проект:**
  - `MainActivity` больше не является launcher-активностью, launcher перенесён в `SplashActivity`;
  - в `MainActivity` реализованы запросы runtime-разрешений и системного доступа к хранилищу;
  - в `Application` зарегистрированы `StorageRootPath` и `EnsureStorageAccessAsync`;
  - обновлены стили Android и версия приложения в `S2V.Mobile.Android.csproj`.
- Внесены изменения в `CHANGELOG.md`.

### Файлы
- Добавлены: `Core/Services/Export/MobileExportService.cs`, `Core/Services/Export/MobileExportProgressDialog.cs`, `Mobile/S2V.Mobile/Models/StorageRow.cs`, `Mobile/S2V.Mobile/ViewModels/ExportFormatSettingViewModel.cs`, `Mobile/S2V.Mobile.Android/SplashActivity.cs`.
- Изменены: `Core/Services/Export/PackageExporter.cs`, `Mobile/S2V.Mobile/ViewModels/PackageViewModel.cs`, `Mobile/S2V.Mobile/ViewModels/ExportViewModel.cs`, `Mobile/S2V.Mobile/Views/PackageView.axaml`, `Mobile/S2V.Mobile/Views/PackageView.axaml.cs`, `Mobile/S2V.Mobile/Views/ExportView.axaml`, `Mobile/S2V.Mobile/Views/ExportView.axaml.cs`, `Mobile/S2V.Mobile/App.axaml.cs`, `Mobile/S2V.Mobile/Services/MobilePlatformServices.cs`, `Mobile/S2V.Mobile.Android/Application.cs`, `Mobile/S2V.Mobile.Android/MainActivity.cs`, `Mobile/S2V.Mobile.Android/Properties/AndroidManifest.xml`, `Mobile/S2V.Mobile.Android/S2V.Mobile.Android.csproj`, `Mobile/S2V.Mobile.Android/Resources/values/styles.xml`, `CHANGELOG.md`.

## [Unreleased] — 2026-12-29

### Изменено
- **Package Browser стал главным экраном приложения.** Убран стартовый экран с кнопками Package Browser / Images / Audio / Export и верхняя панель оболочки.
- **Новый интерфейс Package Browser:**
  - AppBar с кнопкой меню, именем открытого VPK, размером и количеством элементов; длинное имя обрезается многоточием. При отсутствии открытого файла показывается надпись `No open files`.
  - Строка навигации и поиска: отображает текущий путь (для корня пакета — `/`), позволяет перейти по введённому пути и искать файлы по имени по всему пакету; при входе в режим поиска поле поиска получает фокус автоматически.
  - Рабочая область на всё оставшееся место: список папок и файлов текущей директории; при отсутствии VPK показывается подсказка открыть файл через меню.
- **Боковая панель (drawer):**
  - Выезжает слева поверх экрана с плавной анимацией.
  - Закрывается свайпом влево, тапом по затемнению и системной кнопкой «Назад».
  - Раскрывающийся раздел `VPK` с плавной анимацией: `Open VPK`, `Save VPK`, `Edit VPK`.
  - `Open VPK` использует существующую логику выбора и чтения VPK; `Save VPK` и `Edit VPK` показывают сообщение `Пока не реализовано`.
  - При открытом VPK показывает прокручиваемое дерево папок и файлов. Стрелка раскрывает/сворачивает узел, тап по папке открывает её в рабочей области и закрывает панель, тап по файлу обрабатывается так же, как в рабочей области.
- Дерево в боковой панели и рабочая область синхронизированы: выбор папки в рабочей области или переход по пути подсвечивает её в дереве и раскрывает родительские узлы.
- Учтены безопасные зоны экрана через `TopLevel.AutoSafeAreaPadding`.
- Для единообразного светлого оформления мобильного интерфейса зафиксирована светлая тема Fluent.
- Внесены изменения в `CHANGELOG.md`.

### Файлы
- Добавлены: `Mobile/S2V.Mobile/Models/PackageTreeNode.cs`, `CHANGELOG.md`.
- Изменены: `Mobile/S2V.Mobile/ViewModels/PackageViewModel.cs`, `Mobile/S2V.Mobile/Models/PackageRow.cs`, `Mobile/S2V.Mobile/Views/PackageView.axaml`, `Mobile/S2V.Mobile/Views/PackageView.axaml.cs`, `Mobile/S2V.Mobile/Views/ShellView.axaml`, `Mobile/S2V.Mobile/App.axaml`, `Mobile/S2V.Mobile/App.axaml.cs`.
- Удалены неиспользуемые экран и модель главного меню: `HomeView.axaml`, `HomeView.axaml.cs`, `HomeViewModel.cs`.

## Ранее

### Добавлено
- Каркас мобильного приложения на Avalonia Android: `Mobile/S2V.Mobile`, `Mobile/S2V.Mobile.Android`, `Platform/Android/S2V.Platform.Android`.
- Package Browser с открытием VPK через SAF, копированием в app-cache, построением дерева папок через `VirtualPackageNode`, навигацией по папкам и строкой пути.
- Выбор файлов через Android SAF и открытие VPK через `ValvePak.Package.Open`.

### Изменено
- Приложение переименовано в **S2Droid** (ID оставлен `com.s2v.mobile`), иконка подключена из корневого `s2v.png`.
- Включена встраиваемая сборка assemblies в Debug APK для стабильного запуска без Fast Deployment.
- Исправлен `ViewLocator` для сопоставления `ViewModel` → `View`.
- `.gitignore` дополнен правилами для Android/Gradle, ключей подписи и секретов; из `MIGRATION.md` убраны личные пути.
