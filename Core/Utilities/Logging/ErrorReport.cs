using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using S2V.Core.Interfaces;
using ValveResourceFormat.ResourceTypes.ModelAnimation2;
using ValveResourceFormat.Utils;

namespace GUI.Utils;

/// <summary>
/// Shared wording and dialog request for showing an error to the user, with advice that depends on the known update state.
/// </summary>
public static class ErrorReport
{
    private const string ReportUrl = "https://s2v.app/ValveResourceFormat/guides/reporting-issues";

    private const string NewerFormatHeading = "This file may use a format that this version of S2V does not support";
    private const string GenericHeading = "An error occurred";

    /// <summary>
    /// Logs the exception and asks the platform UI to show an error dialog.
    /// </summary>
    /// <param name="exception">The exception to report.</param>
    /// <param name="context">What was being done when the exception happened, such as a file path.</param>
    public static void ShowError(Exception exception, string? context = null)
    {
        Log.Error(nameof(ErrorReport), context == null ? exception.ToString() : $"Failed on \"{context}\": {exception}");

        var report = new StringBuilder(512);
        AppendExceptionWithVersion(report, exception, context);

        var text = context == null ? exception.Message : $"{exception.Message}{Environment.NewLine}{context}";

        ShowDialog(GetHeading(exception), text, report.ToString());
    }

    /// <summary>Starts the once per session update check and refreshes the update badge where the UI supports it.</summary>
    public static void ShowUpdateAfterError()
    {
        UpdateChecker.CheckAfterError();
        RefreshUpdateBadge();
    }

    /// <summary>Refreshes the update badge in the platform UI.</summary>
    public static void RefreshUpdateBadge() => PlatformServices.Interaction?.RefreshUpdateBadge();

    /// <summary>
    /// Writes the exception in a code block, followed by the version line the issue bot reads.
    /// </summary>
    public static void AppendExceptionWithVersion(StringBuilder output, Exception exception, string? context = null)
    {
        output.AppendLine("```");

        if (context != null)
        {
            output.Append("Context: ");
            output.AppendLine(context);
            output.AppendLine();
        }

        output.AppendLine(exception.ToString());

        if (exception.Data[AnimationGraph.ExceptionDataKey] is string graphState)
        {
            output.AppendLine();
            output.AppendLine(AnimationGraph.ExceptionDataKey + ":");
            output.Append(graphState);
        }

        output.AppendLine();
        output.Append("S2V ");
        output.Append(PlatformServices.AppInfo.ProductVersion.Replace('+', ' '));
        output.Append(CultureInfo.InvariantCulture, $" on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");

        if (PlatformServices.Environment.GpuRendererAndDriver is { Length: > 0 } gpuRendererAndDriver)
        {
            output.Append(CultureInfo.InvariantCulture, $" ({gpuRendererAndDriver})");
        }

        output.AppendLine();
        output.AppendLine("```");
    }

    public static string GetHeading(Exception exception)
    {
        // These are mostly thrown for versions and types the parsers do not know yet, which a game update can introduce
        var mayBeNewerFormat = exception is UnexpectedMagicException or NotImplementedException or NotSupportedException;

        return mayBeNewerFormat ? NewerFormatHeading : GenericHeading;
    }

    /// <summary>
    /// A sentence about what to do next, based on the recorded update state. Empty for local builds.
    /// </summary>
    public static string GetAdvice() => GetAdvice(UpdateChecker.GetUpdateStatus());

    /// <summary>
    /// Asks the platform UI to show the error dialog with the copyable report.
    /// </summary>
    public static void ShowDialog(string heading, string text, string report)
    {
        ShowUpdateAfterError();

        var status = UpdateChecker.GetUpdateStatus();
        var advice = GetAdvice(status);
        var statusSuggestsUpdate = status is UpdateChecker.UpdateStatus.Unknown or UpdateChecker.UpdateStatus.NewerStable or UpdateChecker.UpdateStatus.NewerDev;
        var canReport = status == UpdateChecker.UpdateStatus.UpToDate;

        PlatformServices.Interaction?.ShowErrorDialog(new ErrorDialogRequest(heading, text, report, advice, statusSuggestsUpdate, canReport));
    }

    public static string GetReportUrl() => ReportUrl;

    private static string GetAdvice(UpdateChecker.UpdateStatus status)
    {
        var state = Settings.Config.Update;
        string newerBuild;

        switch (status)
        {
            case UpdateChecker.UpdateStatus.NewerDev:
                newerBuild = $"dev build {state.LatestDevVersion}";
                break;
            case UpdateChecker.UpdateStatus.NewerStable:
                newerBuild = $"version {state.LatestStableVersion}";
                break;
            case UpdateChecker.UpdateStatus.UpToDate:
                return "You are on the latest build. Report this error with your exact steps.";
            case UpdateChecker.UpdateStatus.Unknown:
                return "Check for updates in the About window and try the latest dev build before reporting this error.";
            default:
                return string.Empty;
        }

        var where = "from the About window";

        if (status == UpdateChecker.UpdateStatus.NewerDev && state.Channel == Settings.UpdateChannel.Stable)
        {
            where = "by switching to the Dev update channel in the About window";
        }

        return $"A newer build ({newerBuild}) is available {where}. Try it before reporting this error.";
    }
}
