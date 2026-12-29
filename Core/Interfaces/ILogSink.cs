using GUI.Utils;

namespace S2V.Core.Interfaces;

/// <summary>Receives application log messages from the core library.</summary>
public interface ILogSink
{
    void Write(Log.Category category, string component, string message);

    void Clear() { }
}
