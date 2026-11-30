# Spectrum PEAK Mod

A BepInEx 5 plugin connecting PEAK to Spectrum's existing Control Center and Game Mods infrastructure.

## Current version

The project version is maintained in `src/Spectrum.PEAK/Spectrum.PEAK.csproj`. Each tagged version produces a complete, versioned install ZIP. Testing builds are published as GitHub pre-releases; Nexus publication and stable promotion happen only after in-game validation.

## Installation

### Vortex
1. Download the versioned `SpectrumPEAKMod-X.Y.Z.zip` from the GitHub release.
2. In Vortex, use **Install From File** and select the ZIP.
3. Enable the mod and deploy.

### Manual
1. Close PEAK.
2. Extract the ZIP into the PEAK game directory (the folder containing `PEAK.exe`).
3. Confirm the plugin is at `BepInEx/plugins/SpectrumPEAKMod/Spectrum.PEAK.dll`.
4. Launch PEAK.

The archive includes the installation notes and changelog. BepInEx and Unity/game assemblies are supplied by the game/mod loader and are not bundled.

## First-run pairing
1. Launch PEAK once so BepInEx creates the plugin configuration.
2. Open `BepInEx/config/rydrake.spectrum.peak.cfg`.
3. Confirm `Connection.EnableIntegration` is enabled, then launch PEAK again.
4. Follow the pairing URL and one-time code shown in the plugin log or in-game Spectrum panel.
5. Approve the intended Twitch account in Spectrum Control Center.

The host token is private. Do not share the BepInEx config file or publish its contents. Disabling the integration stops the connection on the next plugin load; access can also be revoked from Control Center.

## Current test coverage
- F8: Spectrum pairing and connection status panel.
- F10: live log console and item manager.
- F10 local gameplay tests: random eligible item, Scoutmaster, and Nap Berry.
- Control Center: authenticated dashboard test commands routed to the paired player's game session.

For this testing version, start with the F10 local actions in a single-player lobby. Verify each action before testing the corresponding Control Center command. Multiplayer behaviour remains subject to separate runtime validation.

## Build
Requires .NET SDK 10. The plugin targets `netstandard2.1`.

```powershell
dotnet restore Spectrum.PEAK.slnx
dotnet build Spectrum.PEAK.slnx -c Release
```

GitHub Actions builds on pull requests and main-branch pushes. A version tag (`vX.Y.Z`) creates a complete versioned ZIP and a GitHub pre-release. Do not treat a pre-release as stable until runtime testing is complete.

## Architecture
- Twitch identity and authorization: Spectrum Control Center.
- Device pairing and authenticated game session: existing Spectrum Game Mods Worker.
- Twitch Channel Point events: Event Hub.
- Charity donation events: separate Charity Worker/app.
- PEAK multiplayer and gameplay integration: PEAK-specific adapter using the game's native networking.

The mod does not implement Twitch OAuth and does not contain Twitch client secrets.

See `docs/IMPLEMENTATION_STATUS.md`, `docs/ACTION_PLAN.md`, and `docs/SPECTRUM_GAME_MODS_REUSE.md` for implementation detail.
