using System.Diagnostics;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

/// <summary>Headless desktop progress dialog: runs the work directly and reports through the log sink.</summary>
public sealed class HeadlessProgressDialog : IProgressDialog
{
    private readonly long started = Stopwatch.GetTimestamp();
    private Task workCompletion = Task.CompletedTask;
    private string currentText = string.Empty;
    private CancellationTokenSource? cancellation;

    public string Text { get; set; } = string.Empty;

    public bool StayOpenOnCompletion { get; set; }

    public TimeSpan Elapsed => Stopwatch.GetElapsedTime(started);

    public Task WorkCompletion => workCompletion;

    public Func<CancellationToken, Task>? OnProcess { get; set; }

    public void SetProgress(string text)
    {
        currentText = text;
    }

    public void SetBarMax(int count)
    {
    }

    public void SetBarValue(int value)
    {
    }

    public void AppendLine(string text)
    {
        GUI.Utils.Log.Info(nameof(HeadlessProgressDialog), text);
    }

    public void Report(string value) => SetProgress(value);

    public void ShowDialog()
    {
        ShowDialogAsync().GetAwaiter().GetResult();
    }

    public Task ShowDialogAsync()
    {
        cancellation = new CancellationTokenSource();
        workCompletion = Task.Run(async () =>
        {
            if (OnProcess != null)
            {
                await OnProcess(cancellation.Token).ConfigureAwait(false);
            }
        });
        return workCompletion;
    }

    public void Dispose()
    {
        cancellation?.Cancel();
        cancellation?.Dispose();
    }
}
