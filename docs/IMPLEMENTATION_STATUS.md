# Implementation Status

Last updated: 2026-11-30

## Current state

The plugin has a successful buildable BepInEx entry point, Spectrum device pairing, authenticated WebSocket transport, and a game-neutral session snapshot reporting boundary, and a read-only observer for PEAK's live lobby/player state.

### Implemented

- BepInEx plugin entry point, plugin GUID, and version 0.4.0.\n- Read-only PEAK session observer sampling `Peak.Network.NetCode.Session`, `NetCode.Matchmaking`, Photon player list, and `RunManager` on Unity's main thread.\n- Change-only snapshots with player actor IDs/nicknames, lobby ID, local actor ID, host/run state, and game/mod versions.
- Configuration to enable the integration and store the private broadcaster-scoped host credential.
- Device-code pairing through the existing Spectrum Game Mods Worker.
- Control Center approval using the signed-in active Spectrum member identity.
- Authenticated WebSocket connection to the PEAK-specific `PeakHostSession` Durable Object.
- `session.ready` handshake and acknowledged heartbeat.
- Game-neutral snapshot models matching the worker contract: lobby ID, run state, host state, local actor ID, game/mod versions, and player actor IDs/names.
- Thread-safe snapshot buffer so the networking task never calls Unity, Photon, or PEAK APIs.
- Snapshot serializer and change detection; changed snapshots are sent as `session.state` and acknowledged by Game Mods.
- WebSocket frame assembly and a 16 KB inbound message bound.
- Existing Control Center PEAK monitoring section and authenticated session status endpoint.
- Uploaded PEAK Managed assemblies, including Photon PUN/Realtime and Zorro Photon utility libraries.

### Verification state

- [x] Initial plugin build succeeded.
- [x] Connection and pairing protocol inspected against the current Game Mods Worker.
- [x] Session-state schema checked against `PeakHostSession.normalizePeakSessionState`.
- [ ] CI build for version 0.3.0 and artifact upload.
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

## Next implementation gate

Build and test the read-only session observer inside PEAK. Confirm lobby transitions and player joins/leaves are reflected in the Control Center. The observer uses reflection against the verified game types so the CI build does not require a local game installation.

The uploaded original `Assembly-CSharp.dll` is present in the repository, but the GitHub text-file interface cannot return its binary contents. Only request individual decompiled source files once the required game types have been identified.

## Build

Requires .NET SDK 10 and targets `netstandard2.1`.

```powershell
dotnet restore Spectrum.PEAK.slnx
dotnet build Spectrum.PEAK.slnx -c Release
```

Do not install an artifact until its corresponding GitHub Actions build succeeds.
