using BepInEx;
using BepInEx.Logging;
using Spectrum.PEAK.Configuration;
using Spectrum.PEAK.Connection;
using Spectrum.PEAK.Diagnostics;
using Spectrum.PEAK.Session;\nusing UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// Entry point for the Spectrum PEAK BepInEx plugin.
/// The networking layer receives snapshots through a thread-safe buffer;
/// a verified PEAK main-thread adapter will publish those snapshots later.
/// </summary>
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "rydrake.spectrum.peak";
    public const string PluginName = "Spectrum PEAK";
    public const string PluginVersion = "0.4.0";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginSettings Settings { get; private set; } = null!;
    internal static PeakSessionStateBuffer SessionState { get; private set; } = null!;

    private PeakConnectionClient? _connection;\n    private PeakSessionObserver? _sessionObserver;\n    private float _nextSessionPoll;

    private void Awake()
    {
        Log = Logger;
        Settings = new PluginSettings(Config);
        SessionState = new PeakSessionStateBuffer();\n        _sessionObserver = new PeakSessionObserver(SessionState);

        Log.LogInfo($"{PluginName} {PluginVersion} loaded.");
        PluginDiagnostics.LogStartup(Log, Settings);

        _connection = new PeakConnectionClient(
            Settings.EnableIntegration,
            Settings.HostToken,
            Settings.BroadcasterUserId,
            SessionState);
        _connection.Start();
    }

    private void Update()\n    {\n        if (Time.unscaledTime < _nextSessionPoll) return;\n        _nextSessionPoll = Time.unscaledTime + 1f;\n        _sessionObserver?.Poll();\n    }\n\n    private void OnDestroy()
    {
        _connection?.Dispose();
        Log.LogInfo($"{PluginName} shutting down.");
    }
}
