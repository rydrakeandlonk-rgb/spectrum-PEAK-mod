using UnityEngine;

public class WaterFallConfig : CustomSpawnCondition
{
	public MeshRenderer mesh;

	public Transform endRock;

	public Transform rayStart;

	public Transform rayEnd;

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = HelperFunctions.LineCheck(rayStart.position, rayEnd.position, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			((Component)endRock).transform.position = val.point;
			MaterialPropertyBlock val2 = new MaterialPropertyBlock();
			((Renderer)mesh).GetPropertyBlock(val2);
			val2.SetFloat("_WorldPositionY", val.point.y);
			((Renderer)mesh).SetPropertyBlock(val2);
		}
		return true;
	}
}
