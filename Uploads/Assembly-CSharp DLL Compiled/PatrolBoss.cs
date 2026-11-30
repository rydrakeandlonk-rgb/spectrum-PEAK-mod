using UnityEngine;
using pworld.Scripts.Extensions;

public class PatrolBoss : MonoBehaviour
{
	public static PatrolBoss me;

	public GameObject point;

	public void Awake()
	{
		me = this;
	}

	public Vector3 GetPoint()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(point.transform.position + ExtSwizzle.xoy(ExtMath.RandInsideUnitCircle()) * 10f, Vector3.down, ref val, 1000f, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.TerrainMap))))
		{
			return val.point;
		}
		return Vector3.positiveInfinity;
	}
}
