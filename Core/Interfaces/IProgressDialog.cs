namespace S2V.Core.Interfaces;

/// <summary>
/// Platform-neutral progress dialog contract. The desktop and mobile front ends provide the actual window.
/// </summary>
public interface IProgressDialog : IProgress<string>, IDisposable
{
    string Text { get; set; }

    bool StayOpenOnCompletion { get; set; }

    TimeSpan Elapsed { get; }

    Task WorkCompletion { get; }

    Func<CancellationToken, Task>? OnProcess { get; set; }

    void SetProgress(string text);

    void SetBarMax(int count);

    void SetBarValue(int value);

    void AppendLine(string text);

    void ShowDialog();

    Task ShowDialogAsync();
}
