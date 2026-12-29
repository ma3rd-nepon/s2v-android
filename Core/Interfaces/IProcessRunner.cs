namespace S2V.Core.Interfaces;

/// <summary>Result of a completed child process.</summary>
public sealed record ProcessRunResult(int ExitCode, string StandardOutput, string StandardError);

/// <summary>Starts and waits for an external process.</summary>
public interface IProcessRunner
{
    ProcessRunResult Run(string fileName, IReadOnlyList<string> arguments);
}
