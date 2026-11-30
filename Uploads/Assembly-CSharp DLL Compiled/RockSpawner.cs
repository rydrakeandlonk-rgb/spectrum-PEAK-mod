using UnityEngine;

public class RockSpawner : MonoBehaviour
{
	public enum OriginalRotation
	{
		PrefabRotation,
		RaycastNormal
	}

	private struct ReturnData
	{
		public Vector3 pos;

		public Vector3 normal;
	}

	public Vector2 area;

	public GameObject[] rocks;

	public int nrOfSpawns = 500;

	public float downMove;

	public OriginalRotation rotation;

	public bool raycast = true;

	public float minScale = 1f;

	public float maxScale = 2f;

	public float maxRotation = 1f;

	public float rotationPow;

	private void OnDrawGizmosSelected()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawLine(((Component)this).transform.position - area.y * 0.5f * ((Component)this).transform.forward, ((Component)this).transform.position + area.y * 0.5f * ((Component)this).transform.forward);
		Gizmos.DrawLine(((Component)this).transform.position - area.x * 0.5f * ((Component)this).transform.right, ((Component)this).transform.position + area.x * 0.5f * ((Component)this).transform.right);
	}

	public void Go()
	{
		Clear();
		for (int i = 0; i < nrOfSpawns; i++)
		{
			DoSpawn();
		}
	}

	private void Clear()
	{
		for (int num = ((Component)this).transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)((Component)this).transform.GetChild(num)).gameObject);
		}
	}

	private void DoSpawn()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ReturnData? randomPoint = GetRandomPoint();
		if (randomPoint.HasValue)
		{
			GameObject obj = rocks[Random.Range(0, rocks.Length)];
			Quaternion randomRotationWithUp = obj.transform.rotation;
			if (rotation == OriginalRotation.RaycastNormal)
			{
				randomRotationWithUp = HelperFunctions.GetRandomRotationWithUp(randomPoint.Value.normal);
			}
			randomRotationWithUp = Quaternion.Lerp(randomRotationWithUp, Random.rotation, Mathf.Pow(Random.value, rotationPow) * maxRotation);
			GameObject val = Object.Instantiate<GameObject>(obj, randomPoint.Value.pos, randomRotationWithUp, ((Component)this).transform);
			Transform transform = val.transform;
			transform.position += ((Component)this).transform.up * (0f - downMove);
			val.transform.Rotate(((Component)this).transform.eulerAngles, (Space)0);
			Transform transform2 = val.transform;
			transform2.localScale *= Random.Range(minScale, maxScale);
			Physics.SyncTransforms();
		}
	}

	private ReturnData? GetRandomPoint()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.position;
		position += ((Component)this).transform.right * Mathf.Lerp((0f - area.x) * 0.5f, area.x * 0.5f, Random.value);
		position += ((Component)this).transform.forward * Mathf.Lerp((0f - area.y) * 0.5f, area.y * 0.5f, Random.value);
		if (!raycast)
		{
			return new ReturnData
			{
				pos = position,
				normal = Vector3.up
			};
		}
		RaycastHit val = HelperFunctions.LineCheck(position, position + ((Component)this).transform.up * -5000f, HelperFunctions.LayerType.Terrain, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			return new ReturnData
			{
				pos = val.point,
				normal = val.normal
			};
		}
		return null;
	}
}
