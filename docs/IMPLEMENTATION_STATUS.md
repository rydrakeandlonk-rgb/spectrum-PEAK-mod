# Implementation Status

Last updated: 2026-11-30

## Current state

The plugin has a successful buildable BepInEx entry point, Spectrum device pairing, authenticated WebSocket transport, and a game-neutral session snapshot reporting boundary, and a read-only observer for PEAK's live lobby/player state.

### Implemented

- BepInEx plugin entry point, plugin GUID, and version 0.6.0.
- Read-only PEAK session observer sampling `Peak.Network.NetCode.Session`, `NetCode.Matchmaking`, Photon player list, and `RunManager` on Unity's main thread.
- Change-only snapshots with player actor IDs/nicknames, lobby ID, local actor ID, host/run state, and game/mod versions.
- Integration enabled by default, with a one-time migration for existing configurations; users can still disable it afterward.
- Configuration stores the private broadcaster-scoped host credential.
- Device-code pairing through the existing Spectrum Game Mods Worker.
- Control Center approval using the signed-in active Spectrum member identity.
- Authenticated WebSocket connection to the PEAK-specific `PeakHostSession` Durable Object.
- `session.ready` handshake and acknowledged heartbeat.
- Game-neutral snapshot models matching the worker contract: lobby ID, run state, host state, local actor ID, game/mod versions, and player actor IDs/names.
- Thread-safe snapshot buffer so the networking task never calls Unity, Photon, or PEAK APIs.
- Snapshot serializer and change detection; changed snapshots are sent as `session.state` and acknowledged by Game Mods.
- WebSocket frame assembly and a 16 KB inbound message bound.
- Existing Control Center PEAK monitoring section and authenticated session status endpoint; the dashboard lists only connected sessions with an active lobby.
- F8 in-game PEAK pairing/status panel; opens the existing verification URL from the game and displays the pairing state.
- Uploaded PEAK Managed assemblies, including Photon PUN/Realtime and Zorro Photon utility libraries.

### Verification state

- [x] Initial plugin build succeeded.
- [x] Connection and pairing protocol inspected against the current Game Mods Worker.
- [x] Session-state schema checked against `PeakHostSession.normalizePeakSessionState`.
- [ ] CI build for version 0.6.0 and packaged artifact upload.
- [ ] Pairing and connection tested inside PEAK.
- [ ] Live session snapshot reported from PEAK.
- [x] Lobby/player adapter implemented against verified game APIs.
- [ ] Control Center live roster verified in a multiplayer lobby.

### Not implemented

- PEAK-specific lobby lifecycle hooks.
- Runtime verification of lobby, local actor, host state, run state, and player roster inside PEAK.
- Mapping Steam/PEAK player identities to Twitch accounts.
- Any gameplay action or world mutation.
- Event Hub Channel Point delivery.
- Separate Charity Worker event delivery.

## Packaging and configuration changes in 0.6.0

- GitHub Actions packages the DLL inside SpectrumPEAKMod/ so the downloaded artifact has the intended install folder.
- New installs enable the connection by default; existing installs are migrated once without requiring manual configuration edits.

## In-game pairing and active-lobby display in 0.6.0

- F8 opens the Spectrum PEAK pairing/status panel.
- The panel displays the current device code and opens the prefilled Control Center approval URL.
- Control Center hides disconnected accounts and connected sessions without an active lobby.

## Next implementation gate

Build and test the read-only session observer inside PEAK. Confirm lobby transitions and player joins/leaves are reflected in the Control Center. The observer uses reflection against the verified game types so the CI build does not require a local game installation.

The decompiled `Assembly-CSharp` source is retained in `Uploads/Assembly-CSharp DLL Compiled` for reference. The plugin itself uses reflection so CI does not need those game assemblies.

## Build

Requires .NET SDK 10 and targets `netstandard2.1`.

```powershell
dotnet restore Spectrum.PEAK.slnx
dotnet build Spectrum.PEAK.slnx -c Release
```

Do not install an artifact until its corresponding GitHub Actions build succeeds.
