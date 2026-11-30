using UnityEngine;
using UnityEngine.Events;

public class SpineCheck : CustomSpawnCondition
{
	public HelperFunctions.LayerType layerType;

	public UnityEvent successEvent;

	public Transform spine;

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)spine == (Object)null)
		{
			spine = ((Component)this).transform.Find("Spine");
		}
		for (int i = 0; i < spine.childCount - 1; i++)
		{
			Transform child = spine.GetChild(i);
			RaycastHit val = HelperFunctions.LineCheck(to: spine.GetChild(i + 1).position, from: child.position, layerType: layerType, radius: 0f, triggerInteraction: (QueryTriggerInteraction)1);
			if (Object.op_Implicit((Object)(object)val.transform))
			{
				return false;
			}
		}
		successEvent.Invoke();
		return true;
	}
}
