using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// Runtime PEAK item catalogue, diagnostics, manual test spawning and persistent exclusions.
/// Inspection is read-only: it never spawns every item automatically.
/// </summary>
internal sealed class PeakGameplayTestActions
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly List<CatalogueItem> _items = new List<CatalogueItem>();
    private readonly List<PendingScoutmasterTarget> _pendingScoutmasterTargets = new List<PendingScoutmasterTarget>();

    private sealed class PendingScoutmasterTarget
    {
        public GameObject SpawnedObject = null!;
        public Component TargetCharacter = null!;
        public int TargetActorId;
        public float ExpiresAt;
    }
    private readonly HashSet<string> _blocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private int _selectedIndex = -1;

    internal sealed class CatalogueItem
    {
        public string Key = "";
        public string Name = "";
        public string ItemId = "";
        public string SpawnValidity = "UNKNOWN";
        public string PrefabStatus = "NOT CHECKED";
        public string Tags = "not found";
        public string Components = "none";
        public string Behaviour = "not inspected";
        public string Physics = "not inspected";
        public string Error = "";
        public bool IsValid;
        public bool HasPrefab;
        public bool IsBlocked;
        public Component? Definition;
        public GameObject? Prefab;
        public string ReviewStatus => IsBlocked ? "EXCLUDED" :
            (!IsValid || !HasPrefab || Error.Length > 0) ? "ERROR" : "NEEDS TEST";
    }

    public string CatalogueStatus { get; private set; } = "Waiting for PEAK ItemDatabase.";
    public IReadOnlyList<CatalogueItem> Items => _items;
    public int SelectedIndex { get => _selectedIndex; set => _selectedIndex = value >= 0 && value < _items.Count ? value : -1; }
    public CatalogueItem? Selected => _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

    public PeakGameplayTestActions()
    {
        LoadBlockedItems();
    }

    private void LoadBlockedItems()
    {
        _blocked.Clear();
        var saved = Plugin.Settings?.BlockedItemIds?.Value ?? "";
        foreach (var key in saved.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            _blocked.Add(key.Trim());

    }

    public bool RefreshItemCatalogue()
    {
        _items.Clear();
        _selectedIndex = -1;
        try
        {
            var databaseType = ResolveType("ItemDatabase");
            if (databaseType == null) return FailCatalogue("ItemDatabase type is not loaded.");

            var database = ResolveSingleton(databaseType);
            if (database == null) return FailCatalogue("ItemDatabase singleton is not ready.");

            var lookupField = databaseType.GetField("itemLookup", InstanceFlags);
            if (lookupField == null) return FailCatalogue("ItemDatabase.itemLookup was not found.");

            var lookup = lookupField.GetValue(database) as IDictionary;
            if (lookup == null || lookup.Count == 0) return FailCatalogue("ItemDatabase item lookup is empty or unavailable.");

            var report = new StringBuilder();
            report.AppendLine("SPECTRUM PEAK - ITEM CATALOGUE");
            report.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            report.AppendLine("Inspection only: no items were spawned automatically.");
            report.AppendLine(new string('=', 76));

            var exclusionVersion = Plugin.Settings.DefaultExclusionsVersion.Value;
            var applyInitialExclusions = exclusionVersion < 1;
            var applyScoutmastersSoulExclusion = exclusionVersion < 2;
            var applyHardExclusions = exclusionVersion < 5;
            foreach (DictionaryEntry entry in lookup)
            {
                var record = InspectEntry(entry);
                if (record == null) continue;
                if (applyInitialExclusions && IsDefaultExcluded(record))
                    _blocked.Add(record.Key);
                if (applyScoutmastersSoulExclusion && IsScoutmastersSoul(record))
                    _blocked.Add(record.Key);
                if (applyHardExclusions && IsHardExcluded(record))
                    _blocked.Add(record.Key);
                record.IsBlocked = IsHardExcluded(record) || _blocked.Contains(record.Key);
                _items.Add(record);
            }

            Plugin.Settings.BlockedItemIds.Value = String.Join(";", _blocked.OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
            if (applyInitialExclusions)
            {
                Plugin.Settings.DefaultExclusionsVersion.Value = 1;
                Plugin.Settings.DefaultExclusionsSeeded.Value = true;
                Plugin.Log.LogInfo("Applied default PEAK item exclusions v1 (Climbing Chalk, chess pieces, Scout's Honor, and Warp Basketball).");
            }
            if (applyScoutmastersSoulExclusion)
            {
                Plugin.Settings.DefaultExclusionsVersion.Value = 2;
                Plugin.Log.LogInfo("Applied default PEAK item exclusion v2 (Scoutmaster's Soul).");
            }
            if (applyHardExclusions)
            {
                Plugin.Settings.DefaultExclusionsVersion.Value = 5;
                Plugin.Log.LogInfo("Applied hard PEAK summon exclusions v5 (Passport and all C_ chess-piece prefab families, including variants; also detects ChessStabilizer prefabs).");
            }
            Plugin.Settings.Save();
            _items.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
            report.AppendLine("SUMMARY");
            report.AppendLine("Database entries: " + lookup.Count);
            report.AppendLine("Inspected definitions: " + _items.Count);
            report.AppendLine("Valid spawn definitions: " + _items.Count(x => x.IsValid));
            report.AppendLine("Invalid/unknown definitions: " + _items.Count(x => !x.IsValid));
            report.AppendLine("Loaded Resources prefabs: " + _items.Count(x => x.HasPrefab));
            report.AppendLine("Missing Resources prefabs: " + _items.Count(x => !x.HasPrefab));
            report.AppendLine("Manually excluded: " + _items.Count(x => x.IsBlocked));
            report.AppendLine("Eligible random candidates: " + _items.Count(x => x.IsValid && x.HasPrefab && !x.IsBlocked && x.Error.Length == 0));
            report.AppendLine("Needs in-game behaviour test: " + _items.Count(x => x.IsValid && x.HasPrefab && !x.IsBlocked));
            report.AppendLine();
            report.AppendLine("ITEM DETAILS");
            report.AppendLine(new string('=', 76));

            foreach (var item in _items)
            {
                report.AppendLine("[" + item.ReviewStatus + "] " + item.Name);
                report.AppendLine("  Database key: " + item.Key);
                report.AppendLine("  Item ID: " + item.ItemId);
                report.AppendLine("  Spawn validity: " + item.SpawnValidity);
                report.AppendLine("  Resources prefab: " + item.PrefabStatus);
                report.AppendLine("  Tags/category fields: " + item.Tags);
                report.AppendLine("  Components: " + item.Components);
                report.AppendLine("  Spawn-related behaviour signatures: " + item.Behaviour);
                report.AppendLine("  Prefab physics setup: " + item.Physics);
                report.AppendLine("  Runtime spawn result: NOT TESTED (manual test required)");
                if (!String.IsNullOrEmpty(item.Error)) report.AppendLine("  Inspection error: " + item.Error);
                if (item.IsBlocked) report.AppendLine("  Exclusion: persistent manual block");
                report.AppendLine();
            }

            var reportPath = WriteCatalogueReport(report.ToString());
            CatalogueStatus = "Inspected " + _items.Count + " items. Eligible: " +
                _items.Count(x => x.IsValid && x.HasPrefab && !x.IsBlocked && x.Error.Length == 0) +
                " | blocked: " + _items.Count(x => x.IsBlocked) + " | report: " + reportPath;
            Plugin.Log.LogInfo(CatalogueStatus);
            foreach (var item in _items)
                Plugin.Log.LogInfo("PEAK CATALOGUE [" + item.ReviewStatus + "] key=" + item.Key +
                    " name=" + item.Name + " validity=" + item.SpawnValidity +
                    " prefab=" + item.PrefabStatus + " tags=" + item.Tags +
                    (item.Error.Length > 0 ? " error=" + item.Error : ""));
            return true;
        }
        catch (Exception exception)
        {
            return FailCatalogue(exception.GetType().Name + ": " + exception.GetBaseException().Message);
        }
    }

    private CatalogueItem? InspectEntry(DictionaryEntry entry)
    {
        var item = entry.Value as Component;
        var key = entry.Key?.ToString() ?? "null-key";
        if (item == null)
        {
            return new CatalogueItem { Key = key, Name = entry.Value?.GetType().Name ?? "null", Error = "Database value is not a Unity Component.", SpawnValidity = "UNKNOWN", PrefabStatus = "NOT CHECKED" };
        }

        var record = new CatalogueItem { Key = key, Definition = item };
        try
        {
            record.Name = item.gameObject != null ? item.gameObject.name : item.name;
            record.ItemId = ReadMember(item, "itemID") ?? key;
            record.Tags = ReadTagFields(item);
            var validMethod = FindMethod(item.GetType(), "IsValidToSpawn");
            if (validMethod == null)
            {
                record.SpawnValidity = "UNKNOWN (method missing)";
                record.IsValid = false;
            }
            else
            {
                var result = validMethod.Invoke(item, null);
                record.IsValid = result is bool b && b;
                record.SpawnValidity = result is bool ? (record.IsValid ? "VALID" : "INVALID") : "UNKNOWN (non-boolean result)";
            }

            var prefabName = record.Name;
            record.Prefab = String.IsNullOrWhiteSpace(prefabName) ? null : Resources.Load<GameObject>("0_Items/" + prefabName);
            record.HasPrefab = record.Prefab != null;
            record.PrefabStatus = record.HasPrefab ? "LOADED (0_Items/" + prefabName + ")" : "MISSING (0_Items/" + prefabName + ")";
            record.Components = DescribeComponents(record.Prefab != null ? record.Prefab : item.gameObject);
            record.Behaviour = DescribeBehaviour(item, record.Prefab);
            record.Physics = DescribePhysics(record.Prefab != null ? record.Prefab : item.gameObject);
        }
        catch (Exception exception)
        {
            record.Error = exception.GetType().Name + ": " + exception.GetBaseException().Message;
        }
        return record;
    }

    private static string DescribeComponents(GameObject? target)
    {
        if (target == null) return "unavailable";
        try
        {
            return String.Join(", ", target.GetComponents<Component>()
                .Where(component => component != null)
                .Select(component => component!.GetType().FullName ?? component.GetType().Name)
                .Distinct().OrderBy(name => name, StringComparer.Ordinal));
        }
        catch (Exception exception) { return "ERROR: " + exception.GetBaseException().Message; }
    }

    private static string DescribeBehaviour(Component item, GameObject? prefab)
    {
        var signatures = new SortedSet<string>(StringComparer.Ordinal);
        AddBehaviourSignatures(item.GetType(), signatures);
        if (prefab != null)
            foreach (var component in prefab.GetComponents<Component>())
                if (component != null) AddBehaviourSignatures(component.GetType(), signatures);
        return signatures.Count == 0 ? "no recognised spawn/lifecycle methods found" : String.Join("; ", signatures);
    }

    private static string DescribePhysics(GameObject? target)
    {
        if (target == null) return "prefab unavailable";
        try
        {
            var bodies = target.GetComponentsInChildren<Rigidbody>(true);
            if (bodies == null || bodies.Length == 0)
                return "no Rigidbody components found";
            return String.Join(" | ", bodies.Select(body =>
                body.gameObject.name +
                "[kinematic=" + body.isKinematic +
                ",gravity=" + body.useGravity +
                ",collisions=" + body.detectCollisions +
                ",sleeping=" + body.IsSleeping() +
                ",mass=" + body.mass.ToString("0.###") + "]"));
        }
        catch (Exception exception)
        {
            return "ERROR: " + exception.GetBaseException().GetType().Name;
        }
    }

    private static void LogRuntimePhysics(GameObject target, string itemName)
    {
        try
        {
            var bodies = target.GetComponentsInChildren<Rigidbody>(true);
            var detail = bodies == null || bodies.Length == 0
                ? "no Rigidbody components"
                : String.Join(" | ", bodies.Select(body =>
                    body.gameObject.name +
                    "[kinematic=" + body.isKinematic +
                    ",gravity=" + body.useGravity +
                    ",collisions=" + body.detectCollisions +
                    ",sleeping=" + body.IsSleeping() + "]"));
            Plugin.Log.LogInfo("PEAK spawned item physics: " + itemName + " | " + detail);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning("Could not inspect spawned physics for " + itemName + ": " + exception.GetBaseException().GetType().Name);
        }
    }

    private static void AddBehaviourSignatures(Type type, ISet<string> output)
    {
        string[] relevant = { "Spawn", "Awake", "Start", "OnEnable", "OnDisable", "Setup", "Init", "Initialize", "Pickup", "Interact", "Use", "Consume", "OnSpawn", "Wake", "Sleep", "Physics", "Kinematic", "Active", "State" };
        foreach (var method in type.GetMethods(InstanceFlags | BindingFlags.DeclaredOnly))
        {
            if (!relevant.Any(word => method.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
            output.Add(type.Name + "." + method.Name + "(" + String.Join(",", method.GetParameters().Select(p => p.ParameterType.Name)) + ")");
        }
    }

    private static string ReadTagFields(Component item)
    {
        var values = new List<string>();
        for (var type = item.GetType(); type != null; type = type.BaseType)
        {
            foreach (var field in type.GetFields(InstanceFlags | BindingFlags.DeclaredOnly))
                if (field.Name.IndexOf("tag", StringComparison.OrdinalIgnoreCase) >= 0 || field.Name.IndexOf("category", StringComparison.OrdinalIgnoreCase) >= 0)
                    TryAddMemberValue(values, field.Name, () => field.GetValue(item));
            foreach (var property in type.GetProperties(InstanceFlags | BindingFlags.DeclaredOnly))
                if (property.Name.IndexOf("tag", StringComparison.OrdinalIgnoreCase) >= 0 || property.Name.IndexOf("category", StringComparison.OrdinalIgnoreCase) >= 0)
                    if (property.GetIndexParameters().Length == 0 && property.GetMethod != null)
                        TryAddMemberValue(values, property.Name, () => property.GetValue(item, null));
        }
        return values.Count == 0 ? "no tag/category members discovered" : String.Join("; ", values);
    }

    private static void TryAddMemberValue(List<string> values, string name, Func<object?> getter)
    {
        try { values.Add(name + "=" + (getter()?.ToString() ?? "null")); }
        catch (Exception exception) { values.Add(name + "=<error:" + exception.GetBaseException().GetType().Name + ">"); }
    }

    private static string? ReadMember(object target, string name)
    {
        for (var type = target.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField(name, InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null) return field.GetValue(target)?.ToString();
            var property = type.GetProperty(name, InstanceFlags | BindingFlags.DeclaredOnly);
            if (property?.GetMethod != null && property.GetIndexParameters().Length == 0)
                return property.GetValue(target, null)?.ToString();
        }
        return null;
    }

    private static string NormalizeIdentity(CatalogueItem item) =>
        (item.Key + " " + item.Name + " " + item.ItemId + " " + (item.Prefab != null ? item.Prefab.name : ""))
            .Replace("_", "").Replace(" ", "").Replace("'", "").ToLowerInvariant();

    private static bool IsHardExcludedName(string value)
    {
        var rawIdentity = (value ?? "").Trim();
        var identity = rawIdentity.Replace("_", "").Replace(" ", "").Replace("'", "").ToLowerInvariant();
        if (identity.Contains("passport") || identity.Contains("chess")) return true;

        // PEAK's remaining untagged chess pieces use C_ prefabs (for example C_King,
        // C_Bishop_f and C_Rook_m Variant). Require a boundary after the piece name
        // so C_Kingberry / Kingberry Green remain ordinary eligible berries.
        if (Regex.IsMatch(rawIdentity, @"^C[_\\s-]*(King|Queen|Knight|Rook|Bishop|Pawn)(?:$|[\\s_-])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            return true;

        // Match complete catalogue/prefab identities and explicit chess-piece aliases.
        // Never use a loose "king" substring: Green Kingberry is a normal berry.
        string[] chessPieceNames =
        {
            "king", "queen", "knight", "rook", "bishop", "pawn",
            "kingpiece", "queenpiece", "knightpiece", "rookpiece", "bishoppiece", "pawnpiece",
            "chessking", "chessqueen", "chessknight", "chessrook", "chessbishop", "chesspawn"
        };
        return chessPieceNames.Contains(identity, StringComparer.OrdinalIgnoreCase);
    }

    private static bool HasChessStabilizer(CatalogueItem item)
    {
        try
        {
            return HasChessStabilizer(item.Prefab) ||
                (item.Definition != null && HasChessStabilizer(item.Definition.gameObject));
        }
        catch { return false; }
    }

    private static bool HasChessStabilizer(GameObject? target)
    {
        if (target == null) return false;
        try
        {
            return target.GetComponentsInChildren<Component>(true)
                .Any(component => component != null &&
                    String.Equals(component.GetType().Name, "ChessStabilizer", StringComparison.Ordinal));
        }
        catch { return false; }
    }

    private static bool IsHardExcluded(CatalogueItem item) =>
        IsHardExcludedName(item.Key) ||
        IsHardExcludedName(item.Name) ||
        IsHardExcludedName(item.ItemId) ||
        (item.Prefab != null && IsHardExcludedName(item.Prefab.name)) ||
        HasChessStabilizer(item);

    private static bool IsDefaultExcluded(CatalogueItem item)
    {
        var identity = NormalizeIdentity(item);
        return identity.Contains("climbingchalk") ||
            identity.Contains("chess") ||
            identity.Contains("scoutshonor") ||
            identity.Contains("warpsketball") ||
            identity.Contains("warpbasketball");
    }

    private static bool IsScoutmastersSoul(CatalogueItem item) =>
        NormalizeIdentity(item).Contains("scoutmasterssoul");

    public void ToggleSelectedBlock()
    {
        var item = Selected;
        if (item == null) return;
        if (IsHardExcluded(item))
        {
            Plugin.Log.LogWarning("PEAK item " + item.Key + " is a hard exclusion and cannot be unblocked.");
            return;
        }
        if (_blocked.Contains(item.Key)) _blocked.Remove(item.Key);
        else _blocked.Add(item.Key);
        item.IsBlocked = _blocked.Contains(item.Key);
        Plugin.Settings.BlockedItemIds.Value = String.Join(";", _blocked.OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
        Plugin.Settings.Save();
        Plugin.Log.LogInfo("PEAK item " + item.Key + (item.IsBlocked ? " blocked from random rewards." : " unblocked for random rewards."));
        RefreshItemCatalogue();
        SelectedIndex = _items.FindIndex(x => String.Equals(x.Key, item.Key, StringComparison.OrdinalIgnoreCase));
    }

    public bool TrySpawnSelectedItem(out string message) =>
        TrySpawnSelectedItem(ReadLocalActorId(), out message);

    public bool TrySpawnSelectedItem(int targetActorId, out string message)
    {
        var item = Selected;
        if (item == null) { message = "Select an item first."; return false; }
        if (IsHardExcluded(item)) { message = "This item is permanently excluded from summoning (Passport/chess items)."; return false; }
        if (!item.HasPrefab) { message = "Cannot spawn: prefab is missing."; return false; }
        return TrySpawnItem(item.Name, targetActorId, out message);
    }

    public bool TrySpawnRandomItem(out string message) =>
        TrySpawnRandomItem(ReadLocalActorId(), out message);

    public bool TrySpawnRandomItem(int targetActorId, out string message)
    {
        var eligible = _items.Where(x => x.IsValid && x.HasPrefab && !x.IsBlocked && !IsHardExcluded(x) && x.Error.Length == 0).ToList();
        if (eligible.Count == 0)
        {
            if (!RefreshItemCatalogue()) { message = "Random item spawn unavailable: " + CatalogueStatus; return false; }
            eligible = _items.Where(x => x.IsValid && x.HasPrefab && !x.IsBlocked && !IsHardExcluded(x) && x.Error.Length == 0).ToList();
        }
        if (eligible.Count == 0) { message = "No eligible, unblocked items are available."; return false; }
        return TrySpawnItem(eligible[UnityEngine.Random.Range(0, eligible.Count)].Name, targetActorId, out message);
    }


    /// <summary>Rolls the Twitch-only rare summon, preserving exactly one outcome per redemption.</summary>
    public bool TrySpawnRandomRedemption(int targetActorId, out string message)
    {
        var rareRoll = UnityEngine.Random.Range(0, 1000);
        Plugin.Log.LogInfo("PEAK Twitch summon roll: 1-in-1000 Scoutmaster chance | roll=" + (rareRoll + 1) +
            " | target_actor=" + targetActorId + ".");
        if (rareRoll == 0)
        {
            Plugin.Log.LogInfo("PEAK rare summon triggered: Scoutmaster replaces the normal random item.");
            return TrySpawnScoutmasterForRedemption(targetActorId, out message);
        }

        return TrySpawnRandomItem(targetActorId, out message);
    }

    private bool TrySpawnScoutmasterForRedemption(int targetActorId, out string message)
    {
        try
        {
            if (!TryResolveLocalTargetCharacter(targetActorId, out var targetCharacter, out var targetError))
                return FailScoutmaster(targetError, out message);

            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            if (photonType == null)
                return FailScoutmaster("PhotonNetwork type is not loaded.", out message);

            var isMaster = ReadStaticBool(photonType, "IsMasterClient");
            var methodName = isMaster ? "InstantiateRoomObject" : "Instantiate";
            var instantiate = photonType.GetMethods(StaticFlags).FirstOrDefault(method =>
            {
                if (method.Name != methodName) return false;
                var parameters = method.GetParameters();
                return parameters.Length == 5 &&
                    parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(Vector3) &&
                    parameters[2].ParameterType == typeof(Quaternion) &&
                    parameters[3].ParameterType == typeof(byte) &&
                    parameters[4].ParameterType == typeof(object[]);
            });
            if (instantiate == null)
                return FailScoutmaster("PhotonNetwork." + methodName + " Scoutmaster spawn overload was not found.", out message);

            var forward = Vector3.ProjectOnPlane(GetPlayerLookDirection(targetCharacter!), Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.001f)
                return FailScoutmaster("The target player's facing direction is unavailable.", out message);

            var centerProperty = targetCharacter!.GetType().GetProperty("Center", InstanceFlags);
            if (!(centerProperty?.GetValue(targetCharacter) is Vector3 targetCenter))
                return FailScoutmaster("The target player's live Character.Center position is unavailable.", out message);

            var position = targetCenter + forward * 18f + Vector3.up * 2f;
            var rotation = Quaternion.LookRotation(forward, Vector3.up);
            var spawned = instantiate.Invoke(null, new object?[] {
                "Character_Scoutmaster", position, rotation, (byte)0, null
            }) as GameObject;
            if (spawned == null)
                return FailScoutmaster("PhotonNetwork." + methodName + " returned no Scoutmaster object.", out message);

            var characterType = ResolveType("Character");
            var spawnedCharacter = characterType != null
                ? spawned.GetComponentInChildren(characterType, true) as Component
                : null;
            if (spawnedCharacter == null)
            {
                TryDestroyNetworkObject(spawned);
                return FailScoutmaster("The spawned Scoutmaster prefab did not contain a Character component.", out message);
            }

            _pendingScoutmasterTargets.Add(new PendingScoutmasterTarget
            {
                SpawnedObject = spawned,
                TargetCharacter = targetCharacter,
                TargetActorId = targetActorId,
                ExpiresAt = Time.unscaledTime + 8f
            });

            message = "Scoutmaster spawned for paired player actor " + targetActorId + "; assigning its target.";
            Plugin.Log.LogInfo("PEAK Scoutmaster spawn confirmed: target_actor=" + targetActorId +
                ", network_method=" + methodName + ", requested_position=" + position +
                ", requested_rotation=" + rotation.eulerAngles + ".");
            return true;
        }
        catch (Exception exception)
        {
            return FailScoutmaster(exception.GetBaseException().GetType().Name + ": " +
                exception.GetBaseException().Message, out message);
        }
    }

    /// <summary>Completes Scoutmaster target assignment after Unity has run the prefab's Start lifecycle.</summary>
    public void ProcessPendingScoutmasterTargets()
    {
        for (var index = _pendingScoutmasterTargets.Count - 1; index >= 0; index--)
        {
            var pending = _pendingScoutmasterTargets[index];
            if (pending.SpawnedObject == null || pending.TargetCharacter == null)
            {
                Plugin.Log.LogWarning("PEAK Scoutmaster target assignment cancelled because the spawned object or target player disappeared. target_actor=" + pending.TargetActorId + ".");
                _pendingScoutmasterTargets.RemoveAt(index);
                continue;
            }

            var scoutmasterType = ResolveType("Scoutmaster");
            var scoutmaster = scoutmasterType != null
                ? pending.SpawnedObject.GetComponentInChildren(scoutmasterType, true) as Component
                : null;
            if (scoutmaster != null)
            {
                var viewField = scoutmasterType!.GetField("view", InstanceFlags);
                if (viewField?.GetValue(scoutmaster) != null)
                {
                    var setTarget = scoutmasterType.GetMethods(InstanceFlags).FirstOrDefault(method =>
                    {
                        if (method.Name != "SetCurrentTarget") return false;
                        var parameters = method.GetParameters();
                        return parameters.Length == 2 &&
                            parameters[0].ParameterType.Name == "Character" &&
                            parameters[1].ParameterType == typeof(float);
                    });
                    if (setTarget == null)
                    {
                        Plugin.Log.LogWarning("Spawned PEAK Scoutmaster has no SetCurrentTarget(Character, Single) method.");
                        _pendingScoutmasterTargets.RemoveAt(index);
                        continue;
                    }

                    setTarget.Invoke(scoutmaster, new object?[] { pending.TargetCharacter, 120f });
                    Plugin.Log.LogInfo("PEAK rare Scoutmaster target assigned: target_actor=" + pending.TargetActorId + ", forced_seconds=120.");
                    _pendingScoutmasterTargets.RemoveAt(index);
                    continue;
                }
            }

            if (Time.unscaledTime >= pending.ExpiresAt)
            {
                Plugin.Log.LogWarning("PEAK Scoutmaster spawned, but its target could not be assigned before timeout. target_actor=" + pending.TargetActorId + ".");
                _pendingScoutmasterTargets.RemoveAt(index);
            }
        }
    }

    /// <summary>
    /// Runs the vanilla Nap Berry consumption path on the local player. The real
    /// networked item is instantiated, assigned to the local character, and its
    /// ConsumeDelayed coroutine invokes the prefab's normal OnConsumed actions.
    /// </summary>
    public bool TryApplyNapBerrySleep(out string message) =>
        TryApplyNapBerrySleep(ReadLocalActorId(), out message);

    public bool TryApplyNapBerrySleep(int targetActorId, out string message)
    {
        GameObject? spawnedObject = null;
        try
        {
            if (!TryResolveLocalTargetCharacter(targetActorId, out var localCharacter, out var targetError))
                return FailSleep(targetError, out message);
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            if (photonType == null) return FailSleep("PhotonNetwork type is not loaded.", out message);

            if (_items.Count == 0 && !RefreshItemCatalogue())
                return FailSleep("The item catalogue is unavailable: " + CatalogueStatus, out message);

            var napBerry = _items.FirstOrDefault(item =>
            {
                var normalizedName = item.Name.Replace(" ", "").Replace("_", "");
                return item.HasPrefab &&
                    normalizedName.IndexOf("nap", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    normalizedName.IndexOf("berry", StringComparison.OrdinalIgnoreCase) >= 0;
            });
            if (napBerry == null)
                return FailSleep("A Nap Berry prefab was not found in the PEAK item database.", out message);

            var instantiate = photonType.GetMethods(StaticFlags).FirstOrDefault(method =>
            {
                if (method.Name != "Instantiate") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 5 && parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(Vector3) && parameters[2].ParameterType == typeof(Quaternion) &&
                    parameters[3].ParameterType == typeof(byte) && parameters[4].ParameterType == typeof(object[]);
            });
            if (instantiate == null)
                return FailSleep("Expected PhotonNetwork.Instantiate overload was not found.", out message);

            var spawnPosition = GetPlayerForwardSpawnPosition(localCharacter, targetActorId, napBerry.Name);
            spawnedObject = instantiate.Invoke(null, new object?[] {
                "0_Items/" + napBerry.Name, spawnPosition, Quaternion.identity, (byte)0, null
            }) as GameObject;
            if (spawnedObject == null)
                return FailSleep("PhotonNetwork.Instantiate returned no Nap Berry object.", out message);
            Plugin.Log.LogInfo($"PEAK Nap Berry object confirmed: target_actor={targetActorId}, requested_position={spawnPosition}, actual_position={spawnedObject.transform.position}.");

            var itemType = ResolveType("Item");
            var itemComponent = itemType != null ? spawnedObject.GetComponent(itemType) as Component : null;
            if (itemComponent == null)
            {
                TryDestroyNetworkObject(spawnedObject);
                return FailSleep("The spawned Nap Berry does not contain the vanilla Item component.", out message);
            }

            var holderProperty = itemType!.GetProperty("holderCharacter", InstanceFlags);
            if (holderProperty?.CanWrite != true)
            {
                TryDestroyNetworkObject(spawnedObject);
                return FailSleep("The vanilla Item.holderCharacter property was not found.", out message);
            }
            holderProperty.SetValue(itemComponent, localCharacter);

            var consumeMethod = itemType.GetMethods(InstanceFlags).FirstOrDefault(method =>
            {
                if (method.Name != "ConsumeDelayed") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 1 && parameters[0].ParameterType == typeof(bool);
            });
            if (consumeMethod == null)
            {
                TryDestroyNetworkObject(spawnedObject);
                return FailSleep("The vanilla Item.ConsumeDelayed(Boolean) method was not found.", out message);
            }

            var routine = consumeMethod.Invoke(itemComponent, new object?[] { false }) as IEnumerator;
            if (routine == null)
            {
                TryDestroyNetworkObject(spawnedObject);
                return FailSleep("The vanilla Nap Berry consumption routine could not be created.", out message);
            }

            ((MonoBehaviour)itemComponent).StartCoroutine(routine);
            message = "Triggered vanilla Nap Berry consumption using " + napBerry.Name + " for the local player.";
            Plugin.Log.LogInfo(message);
            return true;
        }
        catch (Exception exception)
        {
            if (spawnedObject != null) TryDestroyNetworkObject(spawnedObject);
            return FailSleep(exception.GetType().Name + ": " + exception.GetBaseException().Message, out message);
        }
    }

    // PEAK's Character root can remain at its spawn anchor while its ragdoll/body
    // moves through the world. Use Character.Center (the live torso position), not
    // character.transform.position, as the spatial origin for every item spawn.
    private static Vector3 GetPlayerForwardSpawnPosition(Component targetCharacter, int targetActorId, string itemName)
    {
        var centerProperty = targetCharacter.GetType().GetProperty("Center", InstanceFlags);
        var centerValue = centerProperty?.GetValue(targetCharacter);
        if (!(centerValue is Vector3 playerPosition))
            throw new InvalidOperationException("PEAK Character.Center did not return the target player's live body position.");

        var playerForward = GetPlayerLookDirection(targetCharacter);
        if (playerForward.sqrMagnitude < 0.001f)
            throw new InvalidOperationException("The target player's live look direction is unavailable.");

        playerForward = Vector3.ProjectOnPlane(playerForward, Vector3.up).normalized;
        if (playerForward.sqrMagnitude < 0.001f)
            throw new InvalidOperationException("The target player's horizontal look direction is unavailable.");
        var spawnPosition = playerPosition + playerForward * 1.75f + Vector3.up * 0.75f;
        Plugin.Log.LogInfo(
            $"PEAK spawn positioning: item={itemName}, target_actor={targetActorId}, " +
            $"character_root={targetCharacter.transform.position}, body_center={playerPosition}, " +
            $"forward={playerForward}, spawn_position={spawnPosition}.");
        return spawnPosition;
    }

    // Apply PEAK's own ground-item lifecycle after network instantiation. This
    // enables gravity, makes the Rigidbody dynamic, restores colliders, and
    // applies the game's normal ground-item scale instead of guessing at physics.
    // PEAK's Character root transform is not the authoritative camera/look
    // direction. CharacterData.lookDirection tracks the player's actual facing.
    private static Vector3 GetPlayerLookDirection(Component targetCharacter)
    {
        var dataField = targetCharacter.GetType().GetField("data", InstanceFlags);
        var dataProperty = targetCharacter.GetType().GetProperty("data", InstanceFlags);
        var data = dataField?.GetValue(targetCharacter) ?? dataProperty?.GetValue(targetCharacter);
        if (data == null)
            throw new InvalidOperationException("The target player's CharacterData is unavailable.");

        var dataType = data.GetType();
        var directionField = dataType.GetField("lookDirection", InstanceFlags);
        var directionProperty = dataType.GetProperty("lookDirection", InstanceFlags);
        var value = directionField?.GetValue(data) ?? directionProperty?.GetValue(data);
        if (!(value is Vector3 direction))
            throw new InvalidOperationException("CharacterData.lookDirection was not available as a Vector3.");

        return direction;
    }

    private static bool TrySetItemGroundState(GameObject spawned, string itemName, out string error)
    {
        error = "";
        try
        {
            var itemType = ResolveType("Item");
            var item = itemType != null ? spawned.GetComponentInChildren(itemType, true) as Component : null;
            if (item == null)
            {
                error = "The spawned prefab hierarchy does not contain PEAK's Item component.";
                return false;
            }

            var stateType = ResolveType("ItemState");
            if (stateType == null || !stateType.IsEnum)
            {
                error = "PEAK ItemState enum could not be resolved.";
                return false;
            }

            var groundState = Enum.Parse(stateType, "Ground", ignoreCase: false);
            var setState = itemType!.GetMethods(InstanceFlags).FirstOrDefault(method =>
            {
                if (method.Name != "SetState") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 2 &&
                    parameters[0].ParameterType == stateType &&
                    parameters[1].ParameterType.Name == "Character";
            });
            if (setState == null)
            {
                error = "PEAK Item.SetState(ItemState, Character) was not found.";
                return false;
            }

            setState.Invoke(item, new object?[] { groundState, null });
            var bodies = spawned.GetComponentsInChildren<Rigidbody>(true);
            foreach (var body in bodies)
            {
                body.isKinematic = false;
                body.useGravity = true;
                body.detectCollisions = true;
                body.WakeUp();
            }
            var colliders = spawned.GetComponentsInChildren<Collider>(true);
            foreach (var collider in colliders) collider.enabled = true;
            Plugin.Log.LogInfo("PEAK native Ground state applied: item=" + itemName +
                ", item_component=" + item.GetType().FullName +
                ", rigidbodies_activated=" + bodies.Length +
                ", colliders_enabled=" + colliders.Length + ".");
            if (bodies.Length == 0)
                Plugin.Log.LogWarning("PEAK Ground state applied but no Rigidbody exists in the spawned prefab hierarchy: " + itemName + ".");
            return true;
        }
        catch (Exception exception)
        {
            error = exception.GetBaseException().GetType().Name + ": " + exception.GetBaseException().Message;
            return false;
        }
    }

    private static Quaternion GetPlayerFacingRotation(Component targetCharacter, int targetActorId, string itemName)
    {
        var forward = Vector3.ProjectOnPlane(GetPlayerLookDirection(targetCharacter), Vector3.up);
        if (forward.sqrMagnitude < 0.001f)
            throw new InvalidOperationException("The target player's horizontal look direction is unavailable.");

        forward.Normalize();
        var rotation = Quaternion.LookRotation(forward, Vector3.up);
        Plugin.Log.LogInfo(
            $"PEAK spawn rotation: item={itemName}, target_actor={targetActorId}, " +
            $"player_forward={forward}, spawn_euler={rotation.eulerAngles}.");
        return rotation;
    }

    private static void TryDestroyNetworkObject(GameObject target)
    {
        try
        {
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            var destroy = photonType?.GetMethods(StaticFlags).FirstOrDefault(method =>
            {
                if (method.Name != "Destroy") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 1 && parameters[0].ParameterType.IsAssignableFrom(typeof(GameObject));
            });
            destroy?.Invoke(null, new object?[] { target });
        }
        catch { }
    }

    private static bool FailSleep(string reason, out string message)
    {
        message = "Sleep test failed: " + reason;
        Plugin.Log.LogWarning(message);
        return false;
    }

    private static bool TrySpawnItem(string itemName, int targetActorId, out string message)
    {
        if (IsHardExcludedName(itemName))
            return FailSpawn("Passport and chess-related items are permanently excluded from summoning.", out message);
        try
        {
            if (!TryResolveLocalTargetCharacter(targetActorId, out var localCharacter, out var targetError))
                return FailSpawn(targetError, out message);
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            if (photonType == null) return FailSpawn("PhotonNetwork type is not loaded.", out message);

            var instantiate = photonType.GetMethods(StaticFlags).FirstOrDefault(method =>
            {
                if (method.Name != "Instantiate") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 5 && parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(Vector3) && parameters[2].ParameterType == typeof(Quaternion) &&
                    parameters[3].ParameterType == typeof(byte) && parameters[4].ParameterType == typeof(object[]);
            });
            if (instantiate == null) return FailSpawn("Expected PhotonNetwork.Instantiate overload was not found.", out message);

            var position = GetPlayerForwardSpawnPosition(localCharacter, targetActorId, itemName);
            var rotation = GetPlayerFacingRotation(localCharacter, targetActorId, itemName);
            var spawned = instantiate.Invoke(null, new object?[] { "0_Items/" + itemName, position, rotation, (byte)0, null }) as GameObject;
            if (spawned == null) return FailSpawn("PhotonNetwork.Instantiate returned no object for " + itemName + ".", out message);

            if (!TrySetItemGroundState(spawned, itemName, out var groundStateError))
            {
                Plugin.Log.LogWarning("PEAK item spawned, but its native Ground state could not be applied: " + itemName + " | " + groundStateError);
                LogRuntimePhysics(spawned, itemName);
                message = "Spawned " + itemName + ", but PEAK Ground state could not be applied: " + groundStateError;
                return false;
            }

            Plugin.Log.LogInfo($"PEAK spawned object confirmed: item={itemName}, target_actor={targetActorId}, requested_position={position}, requested_rotation={rotation.eulerAngles}, actual_position={spawned.transform.position}, actual_rotation={spawned.transform.rotation.eulerAngles}.");
            LogRuntimePhysics(spawned, itemName);
            message = "Spawned item into the world: " + itemName + " (PEAK Ground state, player-facing rotation).";
            Plugin.Log.LogInfo(message);
            return true;
        }
        catch (Exception exception) { return FailSpawn(exception.GetType().Name + ": " + exception.GetBaseException().Message, out message); }
    }

    public bool TryCallScoutmasterForTwoMinutes(out string message) =>
        TryCallScoutmasterForTwoMinutes(ReadLocalActorId(), out message);

    public bool TryCallScoutmasterForTwoMinutes(int targetActorId, out string message)
    {
        try
        {
            if (!TryResolveLocalTargetCharacter(targetActorId, out var localCharacter, out var targetError))
                return FailScoutmaster(targetError, out message);
            var scoutmasterType = ResolveType("Scoutmaster");
            if (scoutmasterType == null) return FailScoutmaster("Scoutmaster type is not loaded.", out message);
            var getPrimary = scoutmasterType.GetMethods(StaticFlags).FirstOrDefault(method => method.Name == "GetPrimaryScoutmaster" && method.GetParameters().Length == 1 && method.GetParameters()[0].IsOut);
            if (getPrimary == null) return FailScoutmaster("Scoutmaster.GetPrimaryScoutmaster was not found.", out message);
            var arguments = new object?[] { null };
            var found = getPrimary.Invoke(null, arguments) is bool result && result;
            var scoutmaster = arguments[0];
            if (!found || scoutmaster == null) return FailScoutmaster("No active Scoutmaster was found in this session.", out message);
            var setTarget = scoutmasterType.GetMethods(InstanceFlags).FirstOrDefault(method =>
            {
                if (method.Name != "SetCurrentTarget") return false;
                var p = method.GetParameters();
                return p.Length == 2 && p[0].ParameterType.Name == "Character" && p[1].ParameterType == typeof(float);
            });
            if (setTarget == null) return FailScoutmaster("Scoutmaster.SetCurrentTarget(Character, Single) was not found.", out message);
            setTarget.Invoke(scoutmaster, new[] { localCharacter, (object)120f });
            message = "Vanilla Scoutmaster target request sent for 120 seconds.";
            Plugin.Log.LogInfo(message);
            return true;
        }
        catch (Exception exception) { return FailScoutmaster(exception.GetType().Name + ": " + exception.GetBaseException().Message, out message); }
    }

    private static string WriteCatalogueReport(string content)
    {
        try
        {
            var directory = Path.Combine(BepInEx.Paths.PluginPath, "SpectrumPEAKMod", "Logs");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, "item-catalogue.txt");
            File.WriteAllText(path, content, Encoding.UTF8);
            return path;
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning("Could not write item catalogue report: " + exception.GetBaseException().Message);
            return "file export failed";
        }
    }

    private bool FailCatalogue(string reason)
    {
        CatalogueStatus = "Catalogue unavailable: " + reason;
        Plugin.Log.LogWarning(CatalogueStatus);
        return false;
    }

    private static bool FailSpawn(string reason, out string message)
    {
        message = "Item spawn test failed: " + reason;
        Plugin.Log.LogWarning(message);
        return false;
    }

    private static bool FailScoutmaster(string reason, out string message)
    {
        message = "Scoutmaster test failed: " + reason;
        Plugin.Log.LogWarning(message);
        return false;
    }

    private static int ReadLocalActorId()
    {
        try
        {
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            var localPlayer = photonType?.GetProperty("LocalPlayer", StaticFlags)?.GetValue(null);
            var actorNumber = localPlayer?.GetType().GetProperty("ActorNumber", InstanceFlags)?.GetValue(localPlayer);
            return actorNumber == null ? 0 : Convert.ToInt32(actorNumber);
        }
        catch { return 0; }
    }

    private static bool TryResolveLocalTargetCharacter(int targetActorId, out Component? character, out string error)
    {
        character = null;
        if (targetActorId <= 0)
        {
            error = "The command did not include a valid target PEAK actor ID.";
            return false;
        }

        var photonType = ResolveType("Photon.Pun.PhotonNetwork");
        if (photonType == null || !ReadStaticBool(photonType, "IsConnected") || !ReadStaticBool(photonType, "InRoom"))
        {
            error = "The paired streamer is not currently connected to a PEAK lobby.";
            return false;
        }

        var localActorId = ReadLocalActorId();
        if (localActorId != targetActorId)
        {
            error = "Target mismatch: command is for PEAK actor " + targetActorId +
                " but this paired Twitch channel is connected as actor " + localActorId + ".";
            return false;
        }

        var characterType = ResolveType("Character");
        character = characterType?.GetField("localCharacter", StaticFlags)?.GetValue(null) as Component;
        if (character == null)
        {
            error = "The target streamer's local PEAK character is not available yet.";
            return false;
        }

        error = "";
        return true;
    }

    private static bool ReadStaticBool(Type type, string name)
    {
        var property = type.GetProperty(name, StaticFlags);
        if (property?.GetValue(null) is bool propertyValue) return propertyValue;
        var field = type.GetField(name, StaticFlags);
        return field?.GetValue(null) is bool fieldValue && fieldValue;
    }

    private static object? ResolveSingleton(Type type)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            try
            {
                var property = current.GetProperty("Instance", StaticFlags);
                if (property?.GetMethod?.IsStatic == true)
                {
                    var value = property.GetValue(null);
                    if (value != null) return value;
                }
            }
            catch { }
        }
        return null;
    }

    private static MethodInfo? FindMethod(Type type, string name)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            var method = current.GetMethod(name, InstanceFlags, null, Type.EmptyTypes, null);
            if (method != null) return method;
        }
        return null;
    }

    private static Type? ResolveType(string fullName)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(fullName, false);
            if (type != null) return type;
        }
        return null;
    }
}