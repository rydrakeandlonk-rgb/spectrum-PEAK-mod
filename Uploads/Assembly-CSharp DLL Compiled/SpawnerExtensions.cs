using Peak;
using UnityEngine;

public static class SpawnerExtensions
{
	public static bool HasSpawnTracking(this ISpawner self, out SpawnedItemTracker tracker)
	{
		tracker = null;
		Component val = (Component)((self is Component) ? self : null);
		if (val != null)
		{
			return val.TryGetComponent<SpawnedItemTracker>(ref tracker);
		}
		return false;
	}
}
