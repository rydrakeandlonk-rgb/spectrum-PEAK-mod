using System.Collections.Generic;
using UnityEngine;

public class BeachSpawner : MonoBehaviour
{
	public GameObject[] palmTrees;

	public float radius;

	public Vector2Int treeSpawnRange;

	public List<GameObject> spawned;

	public Transform treeParent;

	public LayerMask layerMask;

	private void Spawn()
	{
		Clear();
		int num = Random.Range(treeSpawnRange.x, treeSpawnRange.y);
		int num2 = 20;
		for (int i = 0; i < num; i++)
		{
			if (!TrySpawn(palmTrees[Random.Range(0, palmTrees.Length)]) && num2 > 0)
			{
				num2--;
				i--;
			}
		}
	}

	private void Clear()
	{
		foreach (GameObject item in spawned)
		{
			Object.DestroyImmediate((Object)(object)item);
		}
		spawned.Clear();
	}

	private bool TrySpawn(GameObject go)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		float num = Random.Range(0f, 360f);
		float num2 = Random.Range(0f, radius);
		Vector3 val = new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * num2 + treeParent.position;
		RaycastHit val2 = default;
		if (Physics.Linecast(val + Vector3.up * 100f, val - Vector3.up * 100f, ref val2, layerMask.value, (QueryTriggerInteraction)0) && ((Component)val2.collider).gameObject.CompareTag("Sand"))
		{
			GameObject val3 = Object.Instantiate<GameObject>(go, val2.point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
			val3.transform.SetParent(treeParent);
			spawned.Add(val3);
			return true;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = new Color(0.73f, 0.57f, 0f);
		Gizmos.DrawWireSphere(treeParent.position, radius);
	}
}
