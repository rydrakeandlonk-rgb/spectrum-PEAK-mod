using BepInEx;
using BepInEx.Logging;
using Spectrum.PEAK.Configuration;
using Spectrum.PEAK.Connection;
using Spectrum.PEAK.Diagnostics;
using Spectrum.PEAK.Session;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// Entry point for the Spectrum PEAK BepInEx plugin.
/// PEAK session data is sampled on Unity's main thread and handed to the
/// background networking layer through a thread-safe buffer.
/// </summary>
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "rydrake.spectrum.peak";
    public const string PluginName = "Spectrum PEAK";
    public const string PluginVersion = "0.6.0";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginSettings Settings { get; private set; } = null!;
    internal static PeakSessionStateBuffer SessionState { get; private set; } = null!;

    private PeakConnectionClient? _connection;
    private PeakSessionObserver? _sessionObserver;
    private PeakGameApiInspector? _gameApiInspector;
    private PeakPairingMenu? _pairingMenu;
    private float _nextSessionPoll;

    private void Awake()
    {
        Log = Logger;
        Settings = new PluginSettings(Config);
        SessionState = new PeakSessionStateBuffer();
        _sessionObserver = new PeakSessionObserver(SessionState);
        _gameApiInspector = new PeakGameApiInspector();

        Log.LogInfo($"{PluginName} {PluginVersion} loaded.");
        PluginDiagnostics.LogStartup(Log, Settings);

        _connection = new PeakConnectionClient(
            Settings.EnableIntegration,
            Settings.HostToken,
            Settings.BroadcasterUserId,
            SessionState);
        _connection.Start();
        _pairingMenu = gameObject.AddComponent<PeakPairingMenu>();
        _pairingMenu.Initialize(_connection);
    }

    private void Update()
    {
        if (Time.unscaledTime < _nextSessionPoll) return;
        _nextSessionPoll = Time.unscaledTime + 1f;
        _sessionObserver?.Poll();
        _gameApiInspector?.Poll();
    }

    private void OnDestroy()
    {
        _connection?.Dispose();
        Log.LogInfo($"{PluginName} shutting down.");
    }
}
