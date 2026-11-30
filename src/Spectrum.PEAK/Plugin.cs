using BepInEx;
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
    public const string PluginVersion = "0.9.0";

    internal static SpectrumLog Log { get; private set; } = null!;
    internal static PluginSettings Settings { get; private set; } = null!;
    internal static PeakSessionStateBuffer SessionState { get; private set; } = null!;

    private PeakConnectionClient? _connection;
    private PeakSessionObserver? _sessionObserver;
    private PeakGameApiInspector? _gameApiInspector;
    private PeakPairingMenu? _pairingMenu;
    private PeakLiveConsole? _liveConsole;
    private float _nextSessionPoll;

    private void Awake()
    {
        Log = new SpectrumLog(Logger);
        Settings = new PluginSettings(Config);
        SessionState = new PeakSessionStateBuffer();
        _sessionObserver = new PeakSessionObserver(SessionState);
        _gameApiInspector = new PeakGameApiInspector();

        Log.LogInfo(PluginName + " " + PluginVersion + " loaded.");
        PluginDiagnostics.LogStartup(Log, Settings);

        _connection = new PeakConnectionClient(
            Settings.EnableIntegration,
            Settings.HostToken,
            Settings.BroadcasterUserId,
            SessionState);
        _connection.Start();

        _pairingMenu = gameObject.AddComponent<PeakPairingMenu>();
        _pairingMenu.Initialize(_connection);

        _liveConsole = gameObject.AddComponent<PeakLiveConsole>();
        _liveConsole.Initialize(Log, Settings);

        Log.LogInfo("In-game live console ready. Press " + Settings.ConsoleToggleKey.Value + " to open it.");
        Log.LogInfo("Manual test controls are available in the F10 console; they do not require Twitch redemptions.");
    }

    private void Update()
    {
        if (Time.unscaledTime < _nextSessionPoll) return;
        _nextSessionPoll = Time.unscaledTime + 1f;
        _sessionObserver?.Poll();
        _gameApiInspector?.Poll();
        _liveConsole?.EnsureCatalogueLoaded();
    }

    private void OnDestroy()
    {
        _connection?.Dispose();
        Log.LogInfo(PluginName + " shutting down.");
        Log.Dispose();
    }
}
