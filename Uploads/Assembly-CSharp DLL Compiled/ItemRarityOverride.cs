using System;
using UnityEngine.Serialization;

[Serializable]
public class ItemRarityOverride
{
	public Rarity Rarity;

	[FormerlySerializedAs("spawnType")]
	public SpawnPool spawnPool;
}
