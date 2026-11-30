using Spectrum.PEAK.Connection;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>Small in-game pairing/status panel. Toggle with F8.</summary>
internal sealed class PeakPairingMenu : MonoBehaviour
{
    private PeakConnectionClient? _connection;
    private bool _visible;
    private Rect _window = new Rect(24f, 80f, 380f, 220f);
    private const int WindowId = 731904;

    public void Initialize(PeakConnectionClient connection) => _connection = connection;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8)) _visible = !_visible;
    }

    private void OnGUI()
    {
        if (!_visible || _connection == null) return;
        _window = GUI.Window(WindowId, _window, DrawWindow, "Spectrum PEAK");
    }

    private void DrawWindow(int id)
    {
        GUILayout.BeginVertical();
        GUILayout.Label("Connection status: " + _connection!.PairingMessage);

        var code = _connection.PairingCode;
        if (!string.IsNullOrEmpty(code))
        {
            GUILayout.Space(8f);
            GUILayout.Label("Pair this game with your Spectrum account:");
            GUILayout.TextField(code);
            if (GUILayout.Button("Open Control Center pairing page"))
            {
                var uri = _connection.VerificationUri;
                if (!string.IsNullOrWhiteSpace(uri)) Application.OpenURL(uri);
            }
            GUILayout.Label("Sign in and approve the pairing in the page that opens.");
        }
        else
        {
            GUILayout.Space(8f);
            GUILayout.Label("If pairing is pending, wait a moment for a code to appear.");
        }

        GUILayout.Space(8f);
        if (GUILayout.Button("Close")) _visible = false;
        GUILayout.EndVertical();
        GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
    }
}
