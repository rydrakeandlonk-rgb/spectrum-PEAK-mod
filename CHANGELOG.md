## 0.6.0
- Add an F8 in-game Spectrum PEAK panel showing pairing status and the current device code.
- Open the existing Control Center approval URL directly from PEAK; no log copying or manual code entry is needed.
- Keep Twitch account approval in Control Center so the existing authenticated consent flow remains in place.

## 0.5.0
- Package the plugin under the correctly named SpectrumPEAKMod folder in GitHub Actions artifacts.
- Enable the Spectrum connection by default for new installations.
- Migrate existing configurations once so users upgrading from earlier versions do not need to manually enable the integration; the setting remains user-configurable afterward.

## 0.4.0
- Added a read-only PEAK session observer using the verified `Peak.Network.NetCode` session and matchmaking APIs.
- Reports Photon player actor IDs and nicknames, local actor ID, lobby ID, host state, run state, and game/mod versions.
- Samples game state on Unity's main thread and publishes only changed snapshots to the thread-safe network buffer.
- Uses reflection so CI can build without bundling PEAK or Photon game assemblies.

# Changelog

## 0.3.0
- Added a thread-safe session snapshot buffer between the future PEAK main-thread adapter and the background WebSocket client.
- Aligned PEAK snapshot models with the Game Mods session-state contract.
- Added a dedicated serializer for `session.state` messages.
- Added snapshot change detection and acknowledgement handling over the authenticated WebSocket.
- Improved WebSocket frame handling, message-size bounds, and heartbeat acknowledgement checks.
- No PEAK gameplay APIs are called yet; no gameplay actions are implemented.

## 0.2.0
- Added Spectrum device-code pairing and authenticated PEAK WebSocket connection.
- Added local configuration for connection enablement and private host credentials.
- Reused existing Spectrum Control Center and Game Mods pairing infrastructure.

## 0.1.0
- Initial BepInEx plugin scaffold and diagnostics.
