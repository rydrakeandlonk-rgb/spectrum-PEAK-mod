using UnityEngine;
using pworld.Scripts.Extensions;

public class BrokenRopeCheck : CustomSpawnCondition
{
	[SerializeField]
	private RopeAnchor anchor;

	[SerializeField]
	private RopeAnchorWithRope ropeAnchorWithRope;

	private PropSpawner.SpawnData lastData;

	public float estimatedMaxRopeLength = 17f;

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		lastData = data;
		float num = estimatedMaxRopeLength / 40f;
		if (data == null)
		{
			data = lastData;
		}
		lastData = data;
		((Component)this).transform.rotation = ExtQuaternion.FromUpAndRightPrioUp(Vector3.down, data.hit.normal);
		Debug.Log((object)$"Anchor {anchor}");
		if ((Object)(object)anchor.anchorPoint == (Object)null)
		{
			anchor.anchorPoint = ((Component)anchor).transform.Find("AnchorPoint");
		}
		Debug.Log((object)$"anchorPoint {anchor.anchorPoint}");
		RaycastHit val = default;
		bool flag = PExt.Raycast(new Ray(((Component)anchor.anchorPoint).transform.position, Vector3.down), ref val, HelperFunctions.LayerType.TerrainMap.ToLayerMask(), 10f);
		float num2 = Vector3.Distance(val.point, ((Component)this).transform.position);
		if (num2 > num * 39f || !flag)
		{
			ropeAnchorWithRope.ropeSegmentLength = 39f;
		}
		else
		{
			ropeAnchorWithRope.ropeSegmentLength = num2 / num - 1f;
		}
		return true;
	}
}
