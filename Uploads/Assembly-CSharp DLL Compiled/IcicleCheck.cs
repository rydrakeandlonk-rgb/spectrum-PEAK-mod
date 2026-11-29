using System.Linq;
using UnityEngine;
using pworld.Scripts.Extensions;

public class IcicleCheck : CustomSpawnCondition
{
	public BoxCollider boxCollider;

	public Vector2 minMax;

	public Vector2 minMaxScale = new Vector2(1f, 1f);

	public Vector3 localStart = new Vector3(0f, 0f, 0f);

	public Vector3 localEnd = new Vector3(0f, 5f, 0f);

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		PropSpawner comp = ((Component)this).GetComponentInParent<PropSpawner>();
		((Component)this).transform.localScale = ExtSwizzle.xxx(ExtDataTypes.PRndRange(minMaxScale));
		Vector3 val = ((Component)boxCollider).transform.TransformPoint(boxCollider.center);
		Vector3 val2 = Vector3.Scale(((Component)boxCollider).transform.lossyScale, boxCollider.size) / 2f;
		if (!LineCheck())
		{
			return false;
		}
		Collider[] array = (from c in Physics.OverlapBox(val, val2, ((Component)boxCollider).transform.rotation)
			where (Object)(object)((Component)c).GetComponentInParent<PropSpawner>() != (Object)(object)comp
			select c).ToArray();
		Collider[] array2 = array;
		foreach (Collider val3 in array2)
		{
			Debug.DrawLine(val, ((Component)val3).transform.position, Color.red);
		}
		Transform transform = ((Component)this).transform;
		transform.position += ExtSwizzle.oxo(ExtDataTypes.PRndRange(Vector2.Scale(Vector2.op_Implicit(((Component)this).transform.lossyScale), minMax)));
		return array.Length == 0;
	}

	public bool LineCheck()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.TransformPoint(localStart);
		Vector3 val2 = ((Component)this).transform.TransformPoint(localEnd);
		RaycastHit val3 = HelperFunctions.LineCheck(val, val2, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		bool flag = !Object.op_Implicit((Object)(object)val3.transform);
		Debug.DrawLine(val, val2, flag ? Color.green : Color.red, 10f);
		return flag;
	}

	public IcicleCheck()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
	}
}
