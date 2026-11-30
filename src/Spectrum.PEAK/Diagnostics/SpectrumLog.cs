using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BepInEx;
using BepInEx.Logging;

namespace Spectrum.PEAK.Diagnostics;

/// <summary>
/// Mirrors every plugin log message to BepInEx and a dedicated, flushed log file.
/// Keeps a bounded in-memory buffer for the in-game live console.
/// </summary>
internal sealed class SpectrumLog : IDisposable
{
    private const int BufferLimit = 600;
    private const int RetainedSessions = 6;
    private readonly ManualLogSource _bepInEx;
    private readonly object _sync = new object();
    private readonly Queue<string> _recent = new Queue<string>();
    private StreamWriter? _writer;

    public string LogFilePath { get; private set; } = string.Empty;

    public SpectrumLog(ManualLogSource bepInEx)
    {
        _bepInEx = bepInEx;
        InitializeFile();
    }

    public void LogInfo(object data) => Write("INFO", data, _bepInEx.LogInfo);
    public void LogMessage(object data) => Write("MESSAGE", data, _bepInEx.LogMessage);
    public void LogWarning(object data) => Write("WARN", data, _bepInEx.LogWarning);
    public void LogError(object data) => Write("ERROR", data, _bepInEx.LogError);
    public void LogDebug(object data) => Write("DEBUG", data, _bepInEx.LogDebug);
    public void LogFatal(object data) => Write("FATAL", data, _bepInEx.LogFatal);

    private void InitializeFile()
    {
        try
        {
            var directory = Path.Combine(Paths.PluginPath, "SpectrumPEAKMod", "Logs");
            Directory.CreateDirectory(directory);
            LogFilePath = Path.Combine(directory, "latest.log");

            if (File.Exists(LogFilePath))
            {
                var archive = Path.Combine(directory, "session-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".log");
                File.Move(LogFilePath, archive);
            }

            _writer = new StreamWriter(new FileStream(LogFilePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                AutoFlush = true
            };
            PruneOldLogs(directory);
            Write("INFO", "Dedicated Spectrum PEAK logger initialized.", null);
            Write("INFO", "Log file: " + LogFilePath, null);
        }
        catch (Exception exception)
        {
            _bepInEx.LogWarning("Could not initialize dedicated Spectrum PEAK log file: " + exception.Message);
        }
    }

    private static void PruneOldLogs(string directory)
    {
        var archives = new DirectoryInfo(directory).GetFiles("session-*.log")
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .Skip(RetainedSessions);
        foreach (var file in archives)
        {
            try { file.Delete(); }
            catch { /* Retention cleanup must never interrupt the game. */ }
        }
    }

    private void Write(string level, object data, Action<object>? forward)
    {
        var message = data?.ToString() ?? "null";
        var line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
            + " [" + level + "] " + message;

        lock (_sync)
        {
            _recent.Enqueue(line);
            while (_recent.Count > BufferLimit) _recent.Dequeue();

            try
            {
                _writer?.WriteLine(line);
                _writer?.Flush();
            }
            catch (Exception exception)
            {
                _bepInEx.LogWarning("Spectrum PEAK file logging failed: " + exception.Message);
                try { _writer?.Dispose(); } catch { }
                _writer = null;
            }
        }

        if (forward != null) forward(data);
    }

    public string[] GetRecentLines(int maximum = 120)
    {
        lock (_sync) return _recent.Skip(Math.Max(0, _recent.Count - maximum)).ToArray();
    }

    public string GetLogText()
    {
        lock (_sync) return String.Join(Environment.NewLine, _recent);
    }

    public void Dispose()
    {
        lock (_sync)
        {
            try
            {
                _writer?.Flush();
                _writer?.Dispose();
            }
            catch { }
            _writer = null;
        }
    }
}
