using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using S2V.Mobile.Android.Platform;
using S2V.Mobile.Services;

namespace S2V.Mobile.Android;

[Application]
public class Application : AvaloniaAndroidApplication<App>
{
    protected Application(nint javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer)
    {
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        MobilePlatformServices.FilePicker = new AndroidFilePickerService();
        MobilePlatformServices.StorageRootPath = global::Android.OS.Environment.ExternalStorageDirectory?.AbsolutePath
            ?? "/storage/emulated/0";
        MobilePlatformServices.EnsureStorageAccessAsync = static () =>
            MainActivity.Current?.EnsureStorageAccessAsync() ?? Task.FromResult(false);

        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }
}
