## 0.19.0
- Exclude all `C_` chess-piece prefab families (King, Queen, Knight, Rook, Bishop, and Pawn), including gendered and named variants that do not carry `ChessStabilizer`.
- Match the `C_` prefix and a complete piece-name boundary so ordinary Kingberry items remain eligible.
- Migrate existing installations to hard-exclusion rules v5; apply the rule to random summons, Twitch summons, and manual selected-item spawning.
- Package as a test-only 0.19.0 build pending in-game verification.

## 0.18.0
- Permanently exclude all six chess-piece identities (King, Queen, Knight, Rook, Bishop, and Pawn) from random Twitch summons and manual item selection.
- Detect chess-piece prefabs through the ChessStabilizer component as well as exact catalogue/prefab identity aliases, avoiding false matches against Green Kingberry.
- Migrate existing installations to hard-exclusion rules v4 without resetting user-managed block settings.
- Package as a test-only 0.18.0 build pending in-game verification.

## 0.17.0
- Add a Twitch-redemption-only 1-in-1,000 Scoutmaster summon; the rare result replaces the normal random item so one redemption creates one summon.
- Spawn the Scoutmaster through PEAK's networked character prefab path, using room-object authority on the Master Client and a player-owned network object for a paired client.
- Assign the newly spawned Scoutmaster to the exact paired broadcaster's local PEAK character for a forced 120-second target window; log spawn and target-assignment failures explicitly.
- Keep the Control Center manual random-item test unchanged and preserve paired-broadcaster routing.
- Package as a test-only 0.17.0 build pending multiplayer runtime validation.

## 0.16.0
- Improve PEAK ground-state spawning by resolving the Item component throughout the prefab hierarchy and reactivating child Rigidbody gravity/collision and collider state after the native Ground transition.
- Add permanent, non-overridable exclusions for Passport and all chess-related items, including prefab-name aliases; apply exclusions to catalogue selection, manual test spawning, and random Twitch summons.
- Improve Airport/hub lobby discovery by falling back to Photon room membership, current room name, and master-client state when PEAK's session wrapper has not caught up.
- Preserve paired-broadcaster routing, Twitch redemption command names, and player-relative spawn positioning.
- Package as a test-only 0.16.0 build pending in-game verification of item physics, Airport lobby visibility, and multiplayer replication.

## 0.13.0
- Spawn local gameplay test items 1.75 metres in front of the local player and slightly above ground level.
- Add dedicated F10 test buttons for Random Item, Scoutmaster, and Nap Berry so all three gameplay actions can be checked in single-player.
- Keep dashboard command support available for follow-up testing against the paired game session.
- Prepare the project for complete versioned Vortex/manual install packages.

## 0.11.0
- Add Scout's Honor and Warp Basketball (Warpsketball) to the default random-spawn exclusions.
- Apply default-exclusion updates to existing installations through a separate versioned migration without resetting user-managed block settings.
- Extend item catalogue reports with prefab Rigidbody configuration and physics/lifecycle method signatures.
- Log the runtime Rigidbody state of each manually spawned test item to help diagnose items that remain suspended.

## 0.10.0
- Restore the in-game random eligible item test button in the F10 Item Manager.
- Spawn random and manually selected test items directly above the local player so they fall onto or around the player.
- Add a vanilla Nap Berry consumption test that applies the real prefab's OnConsumed actions to the local player.
- Add authenticated dashboard command handling for random item, two-minute Scoutmaster, and Nap Berry sleep tests; commands execute on Unity's main thread and return acknowledgements.

## 0.9.0
- Generate a complete per-item PEAK catalogue report when ItemDatabase becomes available, including database key, item ID, spawn validity, Resources prefab status, tag/category members, component list, and spawn/lifecycle method signatures.
- Export the report to `BepInEx/plugins/SpectrumPEAKMod/Logs/item-catalogue.txt` and mirror per-item inspection results into the dedicated mod log.
- Add an F10 Item Manager with searchable catalogue entries, selected-item details, manual host-only spawn testing, and persistent block/unblock controls.
- Persist blocked database keys in BepInEx configuration; seed exclusions for Climbing Chalk and chess-piece entries.
- Keep manual spawn testing separate from random reward eligibility. No items are automatically spawned during startup inspection.
- Random item selection now respects the persistent block list.

## 0.8.0
- Add manual in-game test actions to refresh the dynamic vanilla item catalogue and spawn a random eligible vanilla item in front of the local character.
- Validate item eligibility with PEAK's own `Item.IsValidToSpawn()` method and require the corresponding `0_Items/` Resources prefab.
- Add a host-only test action that invokes PEAK's vanilla Scoutmaster target method for the agreed 120-second duration.
- Expose catalogue refresh, random item spawn, and Scoutmaster test controls in the F10 console. These are local development tests and do not yet process Twitch redemptions.

## 0.7.0
- Add a dedicated Spectrum PEAK session log under `BepInEx/plugins/SpectrumPEAKMod/Logs`, separate from the general BepInEx log.
- Mirror plugin messages to BepInEx, the dedicated file, and a bounded in-memory buffer.
- Rotate previous session logs and retain a limited history.
- Add an in-game live log console, opened with F10 by default, with All, Warnings, and Errors filters and copy-log support.
- Make the console hotkey configurable in the BepInEx configuration.
- Improve ItemDatabase diagnostics so startup, type discovery, singleton resolution, lookup discovery, and final enumeration are individually visible.
- Fix singleton discovery to inspect the ItemDatabase inheritance chain, including the Zorro.Core generic singleton base.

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
