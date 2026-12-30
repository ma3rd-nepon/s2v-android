using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Avalonia.Android;

namespace S2V.Mobile.Android;

[Activity(
    Label = "S2Droid",
    Icon = "@drawable/icon",
    Theme = "@style/S2VTheme.NoActionBar",
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.KeyboardHidden)]
public class MainActivity : AvaloniaMainActivity
{
    private const int OpenDocumentRequestCode = 4107;
    private const int StorageAccessRequestCode = 4108;
    private TaskCompletionSource<global::Android.Net.Uri?>? filePickerCompletion;
    private TaskCompletionSource<bool>? storageAccessCompletion;

    internal static MainActivity? Current { get; private set; }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Current = this;
    }

    protected override void OnDestroy()
    {
        if (ReferenceEquals(Current, this))
        {
            Current = null;
        }

        base.OnDestroy();
    }

    protected override void OnResume()
    {
        base.OnResume();

        if (Build.VERSION.SdkInt >= BuildVersionCodes.R && storageAccessCompletion is not null)
        {
            var completion = Interlocked.Exchange(ref storageAccessCompletion, null);
            completion?.TrySetResult(global::Android.OS.Environment.IsExternalStorageManager);
        }
    }

    internal Task<global::Android.Net.Uri?> PickFileAsync(string title, CancellationToken cancellationToken)
    {
        _ = title;

        if (filePickerCompletion is not null)
        {
            filePickerCompletion.TrySetCanceled();
        }

        var completion = new TaskCompletionSource<global::Android.Net.Uri?>(TaskCreationOptions.RunContinuationsAsynchronously);
        filePickerCompletion = completion;

        if (cancellationToken.CanBeCanceled)
        {
            cancellationToken.Register(() =>
            {
                if (ReferenceEquals(filePickerCompletion, completion))
                {
                    filePickerCompletion = null;
                    completion.TrySetCanceled(cancellationToken);
                }
            });
        }

        var intent = new Intent(Intent.ActionOpenDocument);
        intent.AddCategory(Intent.CategoryOpenable);
        intent.SetType("*/*");
        StartActivityForResult(intent, OpenDocumentRequestCode);

        return completion.Task;
    }

    internal Task<bool> EnsureStorageAccessAsync()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
        {
            if (global::Android.OS.Environment.IsExternalStorageManager)
            {
                return Task.FromResult(true);
            }

            if (storageAccessCompletion is not null)
            {
                return storageAccessCompletion.Task;
            }

            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            storageAccessCompletion = completion;

            try
            {
                var intent = new Intent(
                    global::Android.Provider.Settings.ActionManageAppAllFilesAccessPermission,
                    global::Android.Net.Uri.Parse($"package:{PackageName}"));
                StartActivityForResult(intent, StorageAccessRequestCode);
            }
            catch
            {
                try
                {
                    var intent = new Intent(global::Android.Provider.Settings.ActionManageAllFilesAccessPermission);
                    StartActivityForResult(intent, StorageAccessRequestCode);
                }
                catch
                {
                    Interlocked.Exchange(ref storageAccessCompletion, null);
                    completion.TrySetResult(false);
                }
            }

            return completion.Task;
        }

        var missingPermissions = new List<string>();
        if (CheckSelfPermission(global::Android.Manifest.Permission.ReadExternalStorage) != Permission.Granted)
        {
            missingPermissions.Add(global::Android.Manifest.Permission.ReadExternalStorage);
        }

        if (CheckSelfPermission(global::Android.Manifest.Permission.WriteExternalStorage) != Permission.Granted)
        {
            missingPermissions.Add(global::Android.Manifest.Permission.WriteExternalStorage);
        }

        if (missingPermissions.Count == 0)
        {
            return Task.FromResult(true);
        }

        if (storageAccessCompletion is not null)
        {
            return storageAccessCompletion.Task;
        }

        var permissionCompletion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        storageAccessCompletion = permissionCompletion;
        RequestPermissions([.. missingPermissions], StorageAccessRequestCode);
        return permissionCompletion.Task;
    }

    public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
    {
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

        if (requestCode != StorageAccessRequestCode)
        {
            return;
        }

        var completion = Interlocked.Exchange(ref storageAccessCompletion, null);
        if (completion is null)
        {
            return;
        }

        var granted = grantResults.Length > 0 && Array.TrueForAll(grantResults, static result => result == Permission.Granted);
        completion.TrySetResult(granted);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);

        if (requestCode == StorageAccessRequestCode)
        {
            var storageCompletion = Interlocked.Exchange(ref storageAccessCompletion, null);
            storageCompletion?.TrySetResult(global::Android.OS.Environment.IsExternalStorageManager);
            return;
        }

        if (requestCode != OpenDocumentRequestCode)
        {
            return;
        }

        var completion = Interlocked.Exchange(ref filePickerCompletion, null);
        if (completion is null)
        {
            return;
        }

        if (resultCode == Result.Ok)
        {
            completion.TrySetResult(data?.Data);
        }
        else
        {
            completion.TrySetResult(null);
        }
    }
}
