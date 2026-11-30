using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// Safe, local test actions for the vanilla PEAK item catalogue and Scoutmaster.
/// These are invoked manually from the in-game console; no Twitch event is required.
/// </summary>
internal sealed class PeakGameplayTestActions
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly List<string> _eligibleItems = new List<string>();

    public string CatalogueStatus { get; private set; } = "Not inspected yet.";

    public bool RefreshItemCatalogue()
    {
        _eligibleItems.Clear();
        try
        {
            var databaseType = ResolveType("ItemDatabase");
            if (databaseType == null)
                return FailCatalogue("ItemDatabase type is not loaded.");

            var database = ResolveSingleton(databaseType);
            if (database == null)
                return FailCatalogue("ItemDatabase singleton is not ready.");

            var lookupField = databaseType.GetField("itemLookup", InstanceFlags);
            if (lookupField == null)
                return FailCatalogue("ItemDatabase.itemLookup was not found.");

            var lookup = lookupField.GetValue(database) as IDictionary;
            if (lookup == null || lookup.Count == 0)
                return FailCatalogue("ItemDatabase item lookup is empty or unavailable.");

            var valid = 0;
            var resourceMissing = 0;
            var invalid = 0;
            foreach (DictionaryEntry entry in lookup)
            {
                var item = entry.Value as Component;
                if (item == null || item.gameObject == null) continue;

                var validMethod = FindMethod(item.GetType(), "IsValidToSpawn");
                if (validMethod == null)
                {
                    invalid++;
                    continue;
                }

                if (!(validMethod.Invoke(item, null) is bool canSpawn) || !canSpawn)
                {
                    invalid++;
                    continue;
                }
                valid++;

                var itemName = item.gameObject.name;
                if (String.IsNullOrWhiteSpace(itemName) || Resources.Load<GameObject>("0_Items/" + itemName) == null)
                {
                    resourceMissing++;
                    continue;
                }

                if (!_eligibleItems.Contains(itemName))
                    _eligibleItems.Add(itemName);
            }

            _eligibleItems.Sort(StringComparer.OrdinalIgnoreCase);
            CatalogueStatus = "Eligible world-spawn items: " + _eligibleItems.Count +
                " | valid definitions: " + valid +
                " | invalid by game rules: " + invalid +
                " | missing Resources prefab: " + resourceMissing + ".";
            Plugin.Log.LogInfo("PEAK random-item catalogue refreshed. " + CatalogueStatus);
            if (Plugin.Settings.VerboseLogging.Value)
                Plugin.Log.LogInfo("PEAK eligible item catalogue: " + String.Join(", ", _eligibleItems));
            return _eligibleItems.Count > 0;
        }
        catch (Exception exception)
        {
            return FailCatalogue(exception.GetType().Name + ": " + exception.GetBaseException().Message);
        }
    }

    public bool TrySpawnRandomItem(out string message)
    {
        if (_eligibleItems.Count == 0 && !RefreshItemCatalogue())
        {
            message = "Random item spawn unavailable: " + CatalogueStatus;
            Plugin.Log.LogWarning(message);
            return false;
        }

        try
        {
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            if (photonType == null)
                return FailSpawn("PhotonNetwork type is not loaded.", out message);

            if (!ReadStaticBool(photonType, "IsConnected") || !ReadStaticBool(photonType, "InRoom"))
                return FailSpawn("Join an online PEAK lobby before testing item spawning.", out message);
            if (!ReadStaticBool(photonType, "IsMasterClient"))
                return FailSpawn("This local gameplay test is host-only while broader multiplayer support is on hold.", out message);

            var characterType = ResolveType("Character");
            var localCharacter = characterType?.GetField("localCharacter", StaticFlags)?.GetValue(null) as Component;
            if (localCharacter == null)
                return FailSpawn("Local PEAK character is not available yet.", out message);

            var instantiate = photonType.GetMethods(StaticFlags).FirstOrDefault(method =>
            {
                if (method.Name != "Instantiate") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 5 &&
                    parameters[0].ParameterType == typeof(string) &&
                    parameters[1].ParameterType == typeof(Vector3) &&
                    parameters[2].ParameterType == typeof(Quaternion) &&
                    parameters[3].ParameterType == typeof(byte) &&
                    parameters[4].ParameterType == typeof(object[]);
            });
            if (instantiate == null)
                return FailSpawn("The expected PhotonNetwork.Instantiate overload was not found.", out message);

            var selected = _eligibleItems[UnityEngine.Random.Range(0, _eligibleItems.Count)];
            var characterTransform = localCharacter.transform;
            var spawnPosition = characterTransform.position + characterTransform.forward * 2.25f + Vector3.up * 1.25f;
            var spawned = instantiate.Invoke(null, new object?[]
            {
                "0_Items/" + selected,
                spawnPosition,
                Quaternion.identity,
                (byte)0,
                null
            });

            if (spawned == null)
                return FailSpawn("PhotonNetwork.Instantiate returned no object for " + selected + ".", out message);

            message = "Spawned vanilla item into the world: " + selected + ".";
            Plugin.Log.LogInfo(message);
            return true;
        }
        catch (Exception exception)
        {
            return FailSpawn(exception.GetType().Name + ": " + exception.GetBaseException().Message, out message);
        }
    }

    public bool TryCallScoutmasterForTwoMinutes(out string message)
    {
        try
        {
            var photonType = ResolveType("Photon.Pun.PhotonNetwork");
            if (photonType == null || !ReadStaticBool(photonType, "IsMasterClient"))
                return FailScoutmaster("This test must be run by the PEAK lobby host.", out message);

            var characterType = ResolveType("Character");
            var localCharacter = characterType?.GetField("localCharacter", StaticFlags)?.GetValue(null);
            if (localCharacter == null)
                return FailScoutmaster("Local PEAK character is not available yet.", out message);

            var scoutmasterType = ResolveType("Scoutmaster");
            if (scoutmasterType == null)
                return FailScoutmaster("Scoutmaster type is not loaded.", out message);

            var getPrimary = scoutmasterType.GetMethods(StaticFlags).FirstOrDefault(method =>
                method.Name == "GetPrimaryScoutmaster" && method.GetParameters().Length == 1 &&
                method.GetParameters()[0].IsOut);
            if (getPrimary == null)
                return FailScoutmaster("Scoutmaster.GetPrimaryScoutmaster was not found.", out message);

            var arguments = new object?[] { null };
            var found = getPrimary.Invoke(null, arguments) is bool result && result;
            var scoutmaster = arguments[0];
            if (!found || scoutmaster == null)
                return FailScoutmaster("No active Scoutmaster was found in this session.", out message);

            var setTarget = scoutmasterType.GetMethods(InstanceFlags).FirstOrDefault(method =>
            {
                if (method.Name != "SetCurrentTarget") return false;
                var parameters = method.GetParameters();
                return parameters.Length == 2 && parameters[0].ParameterType.Name == "Character" &&
                    parameters[1].ParameterType == typeof(float);
            });
            if (setTarget == null)
                return FailScoutmaster("Scoutmaster.SetCurrentTarget(Character, Single) was not found.", out message);

            setTarget.Invoke(scoutmaster, new[] { localCharacter, (object)120f });
            message = "Vanilla Scoutmaster target request sent for 120 seconds.";
            Plugin.Log.LogInfo(message);
            return true;
        }
        catch (Exception exception)
        {
            return FailScoutmaster(exception.GetType().Name + ": " + exception.GetBaseException().Message, out message);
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
        message = "Random item test failed: " + reason;
        Plugin.Log.LogWarning(message);
        return false;
    }

    private static bool FailScoutmaster(string reason, out string message)
    {
        message = "Scoutmaster test failed: " + reason;
        Plugin.Log.LogWarning(message);
        return false;
    }

    private static bool ReadStaticBool(Type type, string propertyName)
    {
        var property = type.GetProperty(propertyName, StaticFlags);
        if (property?.GetValue(null) is bool propertyValue) return propertyValue;
        var field = type.GetField(propertyName, StaticFlags);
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
            catch
            {
                // Database assets can exist before their singleton is initialized.
            }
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
