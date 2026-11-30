using System.Linq;
using Spectrum.PEAK.Configuration;
using Spectrum.PEAK.Diagnostics;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>In-game live log viewer and local gameplay test console.</summary>
internal sealed class PeakLiveConsole : MonoBehaviour
{
    private SpectrumLog? _log;
    private PluginSettings? _settings;
    private readonly PeakGameplayTestActions _gameplayTests = new PeakGameplayTestActions();
    private bool _visible;
    private bool _autoScroll = true;
    private int _filter;
    private Vector2 _scroll;
    private Rect _window = new Rect(35f, 55f, 900f, 560f);
    private GUIStyle? _normalStyle;
    private GUIStyle? _warningStyle;
    private GUIStyle? _errorStyle;
    private string _actionStatus = "Ready. Test actions are host-only and do not require Twitch.";
    private const int WindowId = 731905;

    public void Initialize(SpectrumLog log, PluginSettings settings)
    {
        _log = log;
        _settings = settings;
    }

    private void Update()
    {
        if (_settings != null && Input.GetKeyDown(_settings.ConsoleToggleKey.Value))
            _visible = !_visible;
    }

    private void OnGUI()
    {
        if (!_visible || _log == null) return;
        EnsureStyles();
        _window = GUI.Window(WindowId, _window, DrawWindow, "Spectrum PEAK - Live Console");
    }

    private void EnsureStyles()
    {
        if (_normalStyle != null) return;
        _normalStyle = new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true, fontSize = 12 };
        _warningStyle = new GUIStyle(_normalStyle);
        _errorStyle = new GUIStyle(_normalStyle);
    }

    private void DrawWindow(int id)
    {
        GUILayout.BeginVertical();
        GUILayout.BeginHorizontal();
        GUILayout.Label("Filter:");
        if (GUILayout.Toggle(_filter == 0, "All", GUI.skin.button, GUILayout.Width(65f))) _filter = 0;
        if (GUILayout.Toggle(_filter == 1, "Warnings", GUI.skin.button, GUILayout.Width(90f))) _filter = 1;
        if (GUILayout.Toggle(_filter == 2, "Errors", GUI.skin.button, GUILayout.Width(75f))) _filter = 2;
        _autoScroll = GUILayout.Toggle(_autoScroll, "Auto-scroll", GUILayout.Width(105f));
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Copy recent log", GUILayout.Width(125f)))
            GUIUtility.systemCopyBuffer = _log!.GetLogText();
        if (GUILayout.Button("Close", GUILayout.Width(75f))) _visible = false;
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh item catalogue", GUILayout.Width(170f)))
        {
            var refreshed = _gameplayTests.RefreshItemCatalogue();
            _actionStatus = refreshed ? "Item catalogue refreshed." : _gameplayTests.CatalogueStatus;
        }
        if (GUILayout.Button("Test random item spawn", GUILayout.Width(170f)))
            _gameplayTests.TrySpawnRandomItem(out _actionStatus);
        if (GUILayout.Button("Test Scoutmaster (120s)", GUILayout.Width(190f)))
            _gameplayTests.TryCallScoutmasterForTwoMinutes(out _actionStatus);
        GUILayout.EndHorizontal();
        GUILayout.Label(_gameplayTests.CatalogueStatus);
        GUILayout.Label(_actionStatus);

        var lines = _log!.GetRecentLines(160)
            .Where(line => _filter == 0 ||
                (_filter == 1 && (line.Contains("[WARN]") || line.Contains("[ERROR]") || line.Contains("[FATAL]"))) ||
                (_filter == 2 && (line.Contains("[ERROR]") || line.Contains("[FATAL]"))))
            .ToArray();

        if (_autoScroll) _scroll.y = float.MaxValue;
        _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(_window.height - 175f));
        foreach (var line in lines)
        {
            GUIStyle style;
            string rendered = EscapeRichText(line);
            if (line.Contains("[ERROR]") || line.Contains("[FATAL]"))
            {
                _errorStyle!.normal.textColor = new Color(1f, 0.47f, 0.47f);
                style = _errorStyle;
            }
            else if (line.Contains("[WARN]"))
            {
                _warningStyle!.normal.textColor = new Color(1f, 0.83f, 0.47f);
                style = _warningStyle;
            }
            else
            {
                _normalStyle!.normal.textColor = Color.white;
                style = _normalStyle;
            }
            GUILayout.Label(rendered, style, GUILayout.MinHeight(18f));
        }
        GUILayout.EndScrollView();

        GUILayout.Label("Log file: " + _log.LogFilePath);
        GUILayout.EndVertical();
        GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
    }

    private static string EscapeRichText(string value)
    {
        return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
