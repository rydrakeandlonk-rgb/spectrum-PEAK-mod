using System.Linq;
using Spectrum.PEAK.Configuration;
using Spectrum.PEAK.Diagnostics;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>In-game live log viewer and PEAK item manager.</summary>
internal sealed class PeakLiveConsole : MonoBehaviour
{
    private SpectrumLog? _log;
    private PluginSettings? _settings;
    private PeakGameplayTestActions _gameplayTests = null!;
    private bool _visible;
    private bool _autoScroll = true;
    private bool _catalogueReady;
    private float _nextCatalogueAttempt;
    private int _filter;
    private Vector2 _logScroll;
    private Vector2 _itemScroll;
    private Rect _window = new Rect(35f, 55f, 1050f, 690f);
    private GUIStyle? _normalStyle;
    private GUIStyle? _warningStyle;
    private GUIStyle? _errorStyle;
    private string _actionStatus = "Ready. Local single-player tests do not require Twitch.";
    private string _itemSearch = "";
    private const int WindowId = 731905;

    public void Initialize(SpectrumLog log, PluginSettings settings, PeakGameplayTestActions gameplayTests)
    {
        _log = log;
        _settings = settings;
        _gameplayTests = gameplayTests;
    }

    /// <summary>Called from the Unity main thread until the ItemDatabase is ready.</summary>
    public void EnsureCatalogueLoaded()
    {
        if (_catalogueReady || Time.unscaledTime < _nextCatalogueAttempt) return;
        _nextCatalogueAttempt = Time.unscaledTime + 5f;
        _catalogueReady = _gameplayTests.RefreshItemCatalogue();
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
        _window = GUI.Window(WindowId, _window, DrawWindow, "Spectrum PEAK - Live Console / Item Manager");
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
        GUILayout.Label("Log filter:");
        if (GUILayout.Toggle(_filter == 0, "All", GUI.skin.button, GUILayout.Width(55f))) _filter = 0;
        if (GUILayout.Toggle(_filter == 1, "Warnings", GUI.skin.button, GUILayout.Width(85f))) _filter = 1;
        if (GUILayout.Toggle(_filter == 2, "Errors", GUI.skin.button, GUILayout.Width(65f))) _filter = 2;
        _autoScroll = GUILayout.Toggle(_autoScroll, "Auto-scroll", GUILayout.Width(95f));
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Copy recent log", GUILayout.Width(120f)))
            GUIUtility.systemCopyBuffer = _log!.GetLogText();
        if (GUILayout.Button("Close", GUILayout.Width(65f))) _visible = false;
        GUILayout.EndHorizontal();

        GUILayout.Space(5f);
        GUILayout.Label("ITEM MANAGER");
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Test Random Item", GUILayout.Width(135f)))
            _gameplayTests.TrySpawnRandomItem(out _actionStatus);
        if (GUILayout.Button("Test Scoutmaster", GUILayout.Width(135f)))
            _gameplayTests.TryCallScoutmasterForTwoMinutes(out _actionStatus);
        if (GUILayout.Button("Test Nap Berry", GUILayout.Width(115f)))
            _gameplayTests.TryApplyNapBerrySleep(out _actionStatus);
        if (GUILayout.Button("Refresh + export catalogue", GUILayout.Width(190f)))
        {
            _catalogueReady = _gameplayTests.RefreshItemCatalogue();
            _actionStatus = _catalogueReady ? "Catalogue refreshed and item-catalogue.txt exported." : _gameplayTests.CatalogueStatus;
        }
        if (GUILayout.Button("Copy catalogue report", GUILayout.Width(155f)))
        {
            var path = System.IO.Path.Combine(BepInEx.Paths.PluginPath, "SpectrumPEAKMod", "Logs", "item-catalogue.txt");
            try { GUIUtility.systemCopyBuffer = System.IO.File.ReadAllText(path); _actionStatus = "Full catalogue report copied."; }
            catch (System.Exception exception) { _actionStatus = "Could not read catalogue report: " + exception.Message; }
        }
        GUILayout.Label("Search:");
        _itemSearch = GUILayout.TextField(_itemSearch, GUILayout.MinWidth(160f));
        GUILayout.EndHorizontal();
        GUILayout.Label(_gameplayTests.CatalogueStatus);

        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical(GUILayout.Width(475f));
        GUILayout.Label("Catalogue entries (select one):");
        _itemScroll = GUILayout.BeginScrollView(_itemScroll, GUILayout.Height(230f));
        foreach (var pair in _gameplayTests.Items.Select((item, index) => new { item, index })
            .Where(x => string.IsNullOrEmpty(_itemSearch) ||
                x.item.Name.IndexOf(_itemSearch, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.item.Key.IndexOf(_itemSearch, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.item.ItemId.IndexOf(_itemSearch, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.item.Tags.IndexOf(_itemSearch, System.StringComparison.OrdinalIgnoreCase) >= 0))
        {
            var selected = _gameplayTests.SelectedIndex == pair.index;
            var label = (selected ? "> " : "  ") + "[" + pair.item.ReviewStatus + "] " + pair.item.Name + " (" + pair.item.Key + ")";
            if (GUILayout.Button(label, GUILayout.Height(22f))) _gameplayTests.SelectedIndex = pair.index;
        }
        GUILayout.EndScrollView();
        GUILayout.EndVertical();

        GUILayout.BeginVertical();
        var item = _gameplayTests.Selected;
        if (item == null)
        {
            GUILayout.Label("Select an item to inspect or test it.");
        }
        else
        {
            GUILayout.Label("SELECTED ITEM: " + item.Name);
            GUILayout.Label("Database key: " + item.Key);
            GUILayout.Label("Item ID: " + item.ItemId);
            GUILayout.Label("Spawn validity: " + item.SpawnValidity);
            GUILayout.Label("Prefab: " + item.PrefabStatus);
            GUILayout.Label("Tags: " + item.Tags);
            GUILayout.Label("Components: " + item.Components);
            GUILayout.Label("Behaviour signatures: " + item.Behaviour);
            GUILayout.Label("Review status: " + item.ReviewStatus);
            if (!string.IsNullOrEmpty(item.Error)) GUILayout.Label("Inspection error: " + item.Error);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Spawn selected item", GUILayout.Height(32f)))
                _gameplayTests.TrySpawnSelectedItem(out _actionStatus);
            if (GUILayout.Button(item.IsBlocked ? "Unblock item" : "Block item", GUILayout.Height(32f)))
                _gameplayTests.ToggleSelectedBlock();
            GUILayout.EndHorizontal();
            GUILayout.Label("Manual spawning is separate from random rewards. Blocking only affects random reward eligibility.");
        }
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
        GUILayout.Label(_actionStatus);
        GUILayout.Space(5f);
        GUILayout.Label("LIVE LOG");
        var lines = _log!.GetRecentLines(160)
            .Where(line => _filter == 0 ||
                (_filter == 1 && (line.Contains("[WARN]") || line.Contains("[ERROR]") || line.Contains("[FATAL]"))) ||
                (_filter == 2 && (line.Contains("[ERROR]") || line.Contains("[FATAL]"))))
            .ToArray();
        if (_autoScroll) _logScroll.y = float.MaxValue;
        _logScroll = GUILayout.BeginScrollView(_logScroll, GUILayout.Height(190f));
        foreach (var line in lines)
        {
            GUIStyle style;
            var rendered = EscapeRichText(line);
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