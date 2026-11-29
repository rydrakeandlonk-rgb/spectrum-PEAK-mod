using UnityEngine;
using pworld.Scripts.Extensions;

public class BotSpawner : MonoBehaviour
{
	public GameObject botPrefab;

	private void Go()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SpawnBot(((Component)PatrolBoss.me).transform.position);
	}

	public void SpawnBot(Vector3 spawnPosition)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			if (TrySpawnBot(spawnPosition + ExtSwizzle.xoy(ExtMath.RandInsideUnitCircle()) * 2f))
			{
				break;
			}
		}
		bool TrySpawnBot(Vector3 val)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			Collider[] array = Physics.OverlapSphere(val, 2f);
			foreach (Collider val2 in array)
			{
				if (((Component)val2).gameObject.layer != LayerMask.NameToLayer("Terrain") && ((Component)val2).gameObject.layer != LayerMask.NameToLayer("Prop"))
				{
					return false;
				}
			}
			Object.Instantiate<GameObject>(botPrefab, val, Quaternion.identity);
			return true;
		}
	}
}
