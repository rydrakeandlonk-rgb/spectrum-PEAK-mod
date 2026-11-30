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
    public const string PluginVersion = "0.19.0";

    internal static SpectrumLog Log { get; private set; } = null!;
    internal static PluginSettings Settings { get; private set; } = null!;
    internal static PeakSessionStateBuffer SessionState { get; private set; } = null!;

    private PeakConnectionClient? _connection;
    private PeakSessionObserver? _sessionObserver;
    private PeakGameApiInspector? _gameApiInspector;
    private PeakPairingMenu? _pairingMenu;
    private PeakLiveConsole? _liveConsole;
    private PeakGameplayTestActions? _gameplayTests;
    private float _nextSessionPoll;

    private void Awake()
    {
        Log = new SpectrumLog(Logger);
        Settings = new PluginSettings(Config);
        SessionState = new PeakSessionStateBuffer();
        _sessionObserver = new PeakSessionObserver(SessionState);
        _gameApiInspector = new PeakGameApiInspector();
        _gameplayTests = new PeakGameplayTestActions();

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
        _liveConsole.Initialize(Log, Settings, _gameplayTests);

        Log.LogInfo("In-game live console ready. Press " + Settings.ConsoleToggleKey.Value + " to open it.");
        Log.LogInfo("Manual test controls are available in the F10 console; they do not require Twitch redemptions.");
    }

    private void Update()
    {
        ProcessPendingGameCommands();
        _gameplayTests?.ProcessPendingScoutmasterTargets();
        if (Time.unscaledTime < _nextSessionPoll) return;
        _nextSessionPoll = Time.unscaledTime + 1f;
        _sessionObserver?.Poll();
        _gameApiInspector?.Poll();
        _liveConsole?.EnsureCatalogueLoaded();
    }

    /// <summary>Executes authenticated dashboard commands on Unity's main thread.</summary>
    private void ProcessPendingGameCommands()
    {
        if (_connection == null || _gameplayTests == null) return;
        while (_connection.TryDequeueCommand(out var command) && command != null)
        {
            bool success;
            string result;
            switch (command.Name)
            {
                case "peak.test.random_item":
                    success = _gameplayTests.TrySpawnRandomItem(command.TargetActorId, out result);
                    break;
                case "peak.twitch.summon":
                    success = _gameplayTests.TrySpawnRandomRedemption(command.TargetActorId, out result);
                    break;
                case "peak.test.scoutmaster":
                    success = _gameplayTests.TryCallScoutmasterForTwoMinutes(command.TargetActorId, out result);
                    break;
                case "peak.test.sleep":
                    success = _gameplayTests.TryApplyNapBerrySleep(command.TargetActorId, out result);
                    break;
                default:
                    success = false;
                    result = "Unsupported PEAK test command: " + command.Name;
                    Log.LogWarning(result);
                    break;
            }
            _connection.QueueCommandResult(command.CommandId, success, result);
        }
    }

    private void OnDestroy()
    {
        _connection?.Dispose();
        Log.LogInfo(PluginName + " shutting down.");
        Log.Dispose();
    }
}
