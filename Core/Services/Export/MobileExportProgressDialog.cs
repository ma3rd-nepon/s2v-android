using System.Diagnostics;
using S2V.Core.Interfaces;

namespace GUI.Types.Exporter;

/// <summary>
/// Dialog-free progress adapter used by the mobile export service. It forwards extraction progress to a callback
/// and lets the caller cancel through the cancellation token passed to <see cref="PackageExporter.ExecuteMobileAsync"/>.
/// </summary>
internal sealed class MobileExportProgressDialog : IProgressDialog
{
    private readonly IProgress<MobileExportProgress>? reporter;
    private readonly long started = Stopwatch.GetTimestamp();
    private int current;
    private int total = 1;
    private string currentText = string.Empty;

    public MobileExportProgressDialog(IProgress<MobileExportProgress>? reporter)
    {
        this.reporter = reporter;
        Text = string.Empty;
    }

    public string Text
    {
        get => currentText;
        set
        {
            currentText = value;
            Publish();
        }
    }

    public bool StayOpenOnCompletion { get; set; }

    public TimeSpan Elapsed => Stopwatch.GetElapsedTime(started);

    public Task WorkCompletion => Task.CompletedTask;

    public Func<CancellationToken, Task>? OnProcess { get; set; }

    public void SetProgress(string text)
    {
        currentText = text;
        Publish();
    }

    public void SetBarMax(int count)
    {
        total = Math.Max(1, count);
        Publish();
    }

    public void SetBarValue(int value)
    {
        current = value;
        Publish();
    }

    public void AppendLine(string text)
    {
        if (!string.IsNullOrEmpty(currentText))
        {
            currentText += Environment.NewLine + text;
        }
        else
        {
            currentText = text;
        }

        Publish();
    }

    public void Report(string value) => SetProgress(value);

    public void ShowDialog()
    {
        if (OnProcess is not null)
        {
            OnProcess(CancellationToken.None).GetAwaiter().GetResult();
        }
    }

    public Task ShowDialogAsync()
    {
        return OnProcess?.Invoke(CancellationToken.None) ?? Task.CompletedTask;
    }

    public void Dispose()
    {
    }

    private void Publish()
    {
        reporter?.Report(new MobileExportProgress(currentText, current, total));
    }
}
