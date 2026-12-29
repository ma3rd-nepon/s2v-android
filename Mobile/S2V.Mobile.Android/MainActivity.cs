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
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.KeyboardHidden)]
public class MainActivity : AvaloniaMainActivity
{
    private const int OpenDocumentRequestCode = 4107;
    private TaskCompletionSource<global::Android.Net.Uri?>? filePickerCompletion;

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

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);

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
