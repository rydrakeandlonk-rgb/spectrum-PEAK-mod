using UnityEngine;

namespace Peak;

public class PropSpawner_AmuletStatues : PropSpawner, ILevelGenFinalizer
{
	public bool ReplaceMaterial = true;

	public Material replaceThis;

	public int statueIndex;

	protected override bool IsBasePropSpawner => true;

	protected override GameObject GetPropToSpawn()
	{
		int num = (statueIndex + StatueSpawnRandomizationStep.statueSpawnOffset) % props.Length;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= props.Length)
		{
			num = props.Length - 1;
		}
		return props[num];
	}

	public void OnLevelGenFinished()
	{
		if (!ReplaceMaterial)
		{
			return;
		}
		GameObject gameObject = ((Component)((Component)this).transform.GetChild(0)).gameObject;
		Renderer componentInChildren = ((Component)AllSpawnData[((Component)((Component)this).transform.GetChild(0)).gameObject].hit.collider).gameObject.GetComponentInChildren<Renderer>();
		if (!Object.op_Implicit((Object)(object)componentInChildren))
		{
			Debug.LogWarning((object)"Can't find renderer for material match. Amulet spawner will look weird");
			return;
		}
		Material sharedMaterial = componentInChildren.sharedMaterial;
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		RockMaterialSwapper componentInChildren2 = ((Component)((Component)this).GetComponentInParent<Biome>()).GetComponentInChildren<RockMaterialSwapper>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer val in array)
		{
			Material[] sharedMaterials = val.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if ((Object)(object)replaceThis == (Object)null)
				{
					sharedMaterials[j] = sharedMaterial;
				}
				else if ((Object)(object)sharedMaterials[j] == (Object)(object)replaceThis)
				{
					sharedMaterials[j] = sharedMaterial;
					if (Object.op_Implicit((Object)(object)componentInChildren2))
					{
						componentInChildren2.AddParent(((Component)val).transform);
					}
				}
			}
			val.sharedMaterials = sharedMaterials;
		}
	}
}
