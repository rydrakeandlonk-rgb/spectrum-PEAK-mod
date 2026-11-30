using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace Spectrum.PEAK;

/// <summary>
/// One-shot runtime inspection of PEAK's vanilla item database. This is
/// diagnostic-only: it does not spawn items or modify game state.
/// </summary>
internal sealed class PeakGameApiInspector
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private bool _completed;

    public void Poll()
    {
        if (_completed) return;

        try
        {
            var itemDatabaseType = ResolveType("ItemDatabase");
            if (itemDatabaseType == null) return;

            var database = ResolveDatabaseInstance(itemDatabaseType);
            if (database == null) return;

            var lookup = itemDatabaseType.GetField("itemLookup", InstanceFlags)?.GetValue(database) as IDictionary;
            if (lookup == null || lookup.Count == 0) return;

            var validCount = 0;
            var invalidCount = 0;
            var unknownCount = 0;
            var candidates = new System.Collections.Generic.List<string>();
            var allNames = new System.Collections.Generic.List<string>();

            foreach (DictionaryEntry entry in lookup)
            {
                var item = entry.Value as Component;
                if (item == null) continue;

                var itemName = item.gameObject != null ? item.gameObject.name : item.name;
                var validMethod = item.GetType().GetMethod("IsValidToSpawn", InstanceFlags, null, Type.EmptyTypes, null);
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
            Plugin.Log.LogWarning("PEAK item database inspection will retry: " + exception.GetBaseException().Message);
        }
    }

    private static object? ResolveDatabaseInstance(Type itemDatabaseType)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var singletonType = assembly.GetType("SingletonAsset" + "`" + "1", false);
            if (singletonType == null) continue;

            try
            {
                var closedType = singletonType.MakeGenericType(itemDatabaseType);
                var instanceProperty = closedType.GetProperty("Instance", StaticFlags);
                var instance = instanceProperty?.GetValue(null);
                if (instance != null) return instance;
            }
            catch
            {
                // The game may not have loaded the database singleton yet.
            }
        }

        return itemDatabaseType.GetProperty("Instance", StaticFlags)?.GetValue(null);
    }

    private static string DescribeCandidate(Component item, string itemName)
    {
        var components = item.gameObject.GetComponents(typeof(Component));
        var names = new System.Collections.Generic.List<string>();
        foreach (var component in components)
        {
            if (component != null)
                names.Add(component.GetType().Name);
        }
        names.Sort(StringComparer.Ordinal);
        return itemName + " [item_id=" + ReadItemId(item) + "; components=" + String.Join("|", names) + "]";
    }

    private static string ReadItemId(Component item)
    {
        var field = item.GetType().GetField("itemID", InstanceFlags);
        return field?.GetValue(item)?.ToString() ?? "unknown";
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
