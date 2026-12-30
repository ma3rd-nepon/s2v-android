using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace S2V.Mobile.Android;

[Activity(
    Label = "S2Droid",
    Icon = "@drawable/icon",
    Theme = "@style/S2VTheme.Splash",
    MainLauncher = true,
    NoHistory = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.KeyboardHidden)]
public class SplashActivity : Activity
{
    private const int SplashDurationMilliseconds = 900;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(CreateSplashContent());

        var handler = new Handler(Looper.MainLooper!);
        handler.PostDelayed(LaunchMainActivity, SplashDurationMilliseconds);
    }

    private View CreateSplashContent()
    {
        var root = new FrameLayout(this);
        root.SetBackgroundColor(Color.ParseColor("#FFFFFF"));

        var logo = new ImageView(this);
        logo.SetScaleType(ImageView.ScaleType.FitCenter);

        var packageName = PackageName;
        var logoDrawable = string.IsNullOrEmpty(packageName)
            ? null
            : PackageManager?.GetApplicationIcon(packageName);
        if (logoDrawable is not null)
        {
            logo.SetImageDrawable(logoDrawable);
        }

        var logoSize = Dp(168);
        var logoLayout = new FrameLayout.LayoutParams(logoSize, logoSize, GravityFlags.Center);
        root.AddView(logo, logoLayout);

        var version = new TextView(this)
        {
            Text = GetVersionText(),
            TextSize = 12,
        };
        version.SetTextColor(Color.ParseColor("#5F6368"));

        var versionLayout = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Bottom | GravityFlags.Right);
        var margin = Dp(18);
        versionLayout.SetMargins(0, 0, margin, margin);
        root.AddView(version, versionLayout);

        return root;
    }

    private string GetVersionText()
    {
        try
        {
            var packageName = PackageName;
            if (!string.IsNullOrEmpty(packageName))
            {
                var versionName = PackageManager?.GetPackageInfo(packageName, 0)?.VersionName;
                if (!string.IsNullOrWhiteSpace(versionName))
                {
                    return $"v{versionName}";
                }
            }
        }
        catch
        {
            // Fall back to the display version configured in the project.
        }

        return "v0.2.0";
    }

    private int Dp(float value)
    {
        var density = Resources?.DisplayMetrics?.Density ?? 1f;
        return (int)Math.Round(value * density);
    }

    private void LaunchMainActivity()
    {
        if (IsFinishing || IsDestroyed)
        {
            return;
        }

        StartActivity(new Intent(this, typeof(MainActivity)));
        Finish();
    }
}
