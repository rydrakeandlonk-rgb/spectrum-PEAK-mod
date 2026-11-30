using System;
using System.Linq;
using Spectrum.PEAK.Configuration;
using Spectrum.PEAK.Diagnostics;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>In-game viewer for the same messages written to Spectrum's log file.</summary>
internal sealed class PeakLiveConsole : MonoBehaviour
{
    private SpectrumLog? _log;
    private PluginSettings? _settings;
    private bool _visible;
    private bool _autoScroll = true;
    private int _filter;
    private Vector2 _scroll;
    private Rect _window = new Rect(35f, 55f, 850f, 520f);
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
        _window = GUI.Window(WindowId, _window, DrawWindow, "Spectrum PEAK - Live Console");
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
            GUIUtility.systemCopyBuffer = _log.GetLogText();
        if (GUILayout.Button("Close", GUILayout.Width(75f))) _visible = false;
        GUILayout.EndHorizontal();

        var lines = _log.GetRecentLines(160)
            .Where(line => _filter == 0 ||
                (_filter == 1 && (line.Contains("[WARN]") || line.Contains("[ERROR]") || line.Contains("[FATAL]"))) ||
                (_filter == 2 && (line.Contains("[ERROR]") || line.Contains("[FATAL]"))))
            .ToArray();

        var contentHeight = Math.Max(300f, lines.Length * 20f);
        _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(_window.height - 100f));
        foreach (var line in lines)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                richText = true,
                wordWrap = true,
                fontSize = 12
            };
            var rendered = line;
            if (line.Contains("[ERROR]") || line.Contains("[FATAL]"))
                rendered = "<color=#ff7777>" + EscapeRichText(line) + "</color>";
            else if (line.Contains("[WARN]"))
                rendered = "<color=#ffd479>" + EscapeRichText(line) + "</color>";
            else
                rendered = EscapeRichText(line);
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
