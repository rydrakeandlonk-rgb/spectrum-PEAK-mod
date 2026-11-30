using System;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// One-shot runtime inspection of PEAK's vanilla item database. This is
/// diagnostic-only: it does not spawn items or modify game state.
/// </summary>
internal sealed class PeakGameApiInspector
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private bool _started;
    private bool _typeReported;
    private bool _instanceReported;
    private bool _lookupReported;
    private bool _completed;
    private float _nextRetryLog;

    public void Poll()
    {
        if (_completed) return;

        if (!_started)
        {
            _started = true;
            Plugin.Log.LogInfo("PEAK item database inspector started; waiting for ItemDatabase to become available.");
        }

        try
        {
            var itemDatabaseType = ResolveType("ItemDatabase");
            if (itemDatabaseType == null)
            {
                LogRetry("ItemDatabase type has not appeared in loaded assemblies yet.");
                return;
            }

            if (!_typeReported)
            {
                _typeReported = true;
                Plugin.Log.LogInfo("PEAK item database type found: " + itemDatabaseType.FullName +
                    " (assembly=" + itemDatabaseType.Assembly.GetName().Name + ").");
            }

            var database = ResolveDatabaseInstance(itemDatabaseType);
            if (database == null)
            {
                LogRetry("ItemDatabase type exists, but its SingletonAsset instance is not ready.");
                return;
            }

            if (!_instanceReported)
            {
                _instanceReported = true;
                Plugin.Log.LogInfo("PEAK ItemDatabase singleton resolved: " + database.GetType().FullName + ".");
            }

            var lookupField = itemDatabaseType.GetField("itemLookup", InstanceFlags);
            if (lookupField == null)
            {
                Plugin.Log.LogError("PEAK ItemDatabase.itemLookup field was not found; inspector cannot enumerate vanilla items.");
                _completed = true;
                return;
            }

            var lookup = lookupField.GetValue(database) as IDictionary;
            if (lookup == null)
            {
                LogRetry("ItemDatabase.itemLookup exists but is not available as a dictionary yet.");
                return;
            }

            if (!_lookupReported)
            {
                _lookupReported = true;
                Plugin.Log.LogInfo("PEAK item lookup found. Current entries: " + lookup.Count + ".");
            }

            if (lookup.Count == 0)
            {
                LogRetry("PEAK item lookup is present but currently empty; waiting for item definitions to load.");
                return;
            }

            var validCount = 0;
            var invalidCount = 0;
            var unknownCount = 0;
            var candidates = new List<string>();
            var allNames = new List<string>();

            foreach (DictionaryEntry entry in lookup)
            {
                var item = entry.Value as Component;
                if (item == null) continue;

                var itemName = item.gameObject != null ? item.gameObject.name : item.name;
                var validMethod = FindMethod(item.GetType(), "IsValidToSpawn");
                if (validMethod == null)
                {
                    unknownCount++;
                }
                else
                {
                    var valid = validMethod.Invoke(item, null) is bool result && result;
                    if (valid) validCount++;
                    else invalidCount++;
                }

                if (!String.IsNullOrWhiteSpace(itemName))
                {
                    allNames.Add(itemName);
                    if (itemName.IndexOf("berry", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        itemName.IndexOf("bugle", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        candidates.Add(DescribeCandidate(item, itemName));
                    }
                }
            }

            allNames.Sort(StringComparer.OrdinalIgnoreCase);
            candidates.Sort(StringComparer.OrdinalIgnoreCase);
            Plugin.Log.LogInfo("PEAK item database inspection complete: entries=" + lookup.Count +
                ", valid=" + validCount + ", invalid=" + invalidCount + ", validity_unknown=" + unknownCount + ".");

            foreach (var candidate in candidates)
                Plugin.Log.LogInfo("PEAK item candidate: " + candidate);

            if (Plugin.Settings.VerboseLogging.Value)
                Plugin.Log.LogInfo("PEAK item database names: " + String.Join(", ", allNames));

            _completed = true;
        }
        catch (Exception exception)
        {
            LogRetry("Inspection encountered " + exception.GetType().Name + ": " + exception.GetBaseException().Message);
        }
    }

    private void LogRetry(string message)
    {
        if (Time.unscaledTime < _nextRetryLog) return;
        _nextRetryLog = Time.unscaledTime + 10f;
        Plugin.Log.LogWarning("PEAK item database inspection: " + message);
    }

    private static object? ResolveDatabaseInstance(Type itemDatabaseType)
    {
        // The SingletonAsset<T> base class lives in Zorro.Core on current PEAK
        // builds, so searching only for a global-namespace type is unreliable.
        for (var current = itemDatabaseType; current != null; current = current.BaseType)
        {
            try
            {
                var instanceProperty = current.GetProperty("Instance", StaticFlags);
                if (instanceProperty?.GetMethod?.IsStatic == true)
                {
                    var instance = instanceProperty.GetValue(null);
                    if (instance != null) return instance;
                }
            }
            catch
            {
                // A singleton may exist before its asset is loaded.
            }
        }

        return null;
    }

    private static MethodInfo? FindMethod(Type type, string methodName)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            var method = current.GetMethod(methodName, InstanceFlags, null, Type.EmptyTypes, null);
            if (method != null) return method;
        }
        return null;
    }

    private static string DescribeCandidate(Component item, string itemName)
    {
        var components = item.gameObject.GetComponents(typeof(Component));
        var names = new List<string>();
        foreach (var component in components)
        {
            if (component != null) names.Add(component.GetType().Name);
        }
        names.Sort(StringComparer.Ordinal);
        return itemName + " [item_id=" + ReadItemId(item) + "; components=" + String.Join("|", names) + "]";
    }

    private static string ReadItemId(Component item)
    {
        for (var current = item.GetType(); current != null; current = current.BaseType)
        {
            var field = current.GetField("itemID", InstanceFlags);
            if (field != null) return field.GetValue(item)?.ToString() ?? "null";
        }
        return "unknown";
    }

    private static Type? ResolveType(string fullName)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(fullName, false);
            if (type != null) return type;
        }
        return Type.GetType(fullName + ", Assembly-CSharp", false);
    }
}
