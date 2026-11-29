using UnityEngine;

public class DebugSpawner : MonoBehaviour
{
	public GameObject objToSpawn;

	private void Update()
	{
		if (Application.isEditor && Input.GetKeyDown((KeyCode)48))
		{
			Spawn();
		}
	}

	private void Spawn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = objToSpawn;
		RaycastHit val2 = HelperFunctions.LineCheck(((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.TransformPoint(Vector3.forward * 5000f), HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		Object.Instantiate<GameObject>(val, val2.point, Quaternion.identity);
	}
}
