using Photon.Pun;
using UnityEngine;

public class BingBongSpawnTool : MonoBehaviour
{
	public enum SpawnPos
	{
		BingBong,
		RaycastPos
	}

	public enum SpawnRot
	{
		BingBongRotation,
		Random,
		RaycastNormal,
		Identity
	}

	public float spawnRate = 0.1f;

	public bool auto = true;

	public string folder = "0_Items/";

	public GameObject objectToSpawn;

	public bool bingbongInit;

	public SpawnPos pos;

	public SpawnRot rot;

	public float randomPosRadius;

	public float normalOffsetPos;

	private float counter;

	private void Update()
	{
		counter += Time.unscaledDeltaTime;
		if (!(counter < spawnRate) && (auto || Input.GetKeyDown((KeyCode)323)) && (!auto || Input.GetKey((KeyCode)323)))
		{
			counter = 0f;
			Spawn();
		}
	}

	private void Spawn()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = GetPosition();
		Quaternion rotation = GetRotation();
		PhotonNetwork.Instantiate(folder + ((Object)objectToSpawn).name, position, rotation, (byte)0, (object[])null);
	}

	public Vector3 GetPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.position;
		if (pos == SpawnPos.RaycastPos)
		{
			RaycastHit val2 = HelperFunctions.LineCheck(((Component)this).transform.position, ((Component)this).transform.TransformPoint(Vector3.forward * 5000f), HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
			if (Object.op_Implicit((Object)(object)val2.transform))
			{
				val = val2.point;
				val += val2.normal * normalOffsetPos;
			}
		}
		else if (pos == SpawnPos.BingBong)
		{
			val = ((Component)this).transform.TransformPoint(Vector3.forward * 2f);
		}
		return val + Random.insideUnitSphere * randomPosRadius;
	}

	public Quaternion GetRotation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (rot == SpawnRot.BingBongRotation)
		{
			return ((Component)this).transform.rotation;
		}
		if (rot == SpawnRot.Random)
		{
			return Random.rotation;
		}
		if (rot == SpawnRot.RaycastNormal)
		{
			RaycastHit val = HelperFunctions.LineCheck(((Component)this).transform.position, ((Component)this).transform.TransformPoint(Vector3.forward * 5000f), HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
			return Quaternion.LookRotation(val.normal);
		}
		_ = rot;
		_ = 3;
		return Quaternion.identity;
	}
}
