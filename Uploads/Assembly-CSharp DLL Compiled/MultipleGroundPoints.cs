using System.Linq;
using UnityEngine;

public class MultipleGroundPoints : CustomSpawnCondition
{
	[SerializeField]
	private Transform groundPointsParent;

	public bool showGizmos = true;

	public HelperFunctions.LayerType layerType;

	public float maxAngle = 30f;

	public float checkRange = 5f;

	public float checkHeight;

	public bool embedCheck;

	private void Validate()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		LazyGizmo[] componentsInChildren = ((Component)this).GetComponentsInChildren<LazyGizmo>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Behaviour)componentsInChildren[i]).enabled = showGizmos;
		}
		if (embedCheck && Object.op_Implicit((Object)(object)groundPointsParent))
		{
			Collider[] componentsInChildren2 = ((Component)groundPointsParent).GetComponentsInChildren<Collider>();
			componentsInChildren = ((Component)groundPointsParent).GetComponentsInChildren<LazyGizmo>();
			foreach (LazyGizmo lazyGizmo in componentsInChildren)
			{
				lazyGizmo.radius = checkRange;
				lazyGizmo.color = (OverlapsAnything(componentsInChildren2, ((Component)lazyGizmo).transform.position) ? Color.forestGreen : Color.softRed);
			}
		}
	}

	private void OnValidate()
	{
		Validate();
	}

	private void OnDrawGizmosSelected()
	{
	}

	private bool OverlapsAnything(Collider[] myColliders, Vector3 groundPoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return (from c in Physics.OverlapSphere(groundPoint, checkRange, LayerMask.op_Implicit(HelperFunctions.GetMask(layerType)))
			where !Enumerable.Contains(myColliders, c)
			select c).Any();
	}

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)groundPointsParent))
		{
			groundPointsParent = ((Component)this).transform.Find("GroundPoints");
		}
		if (!Object.op_Implicit((Object)(object)groundPointsParent))
		{
			return false;
		}
		Collider[] componentsInChildren = ((Component)this).GetComponentsInChildren<Collider>();
		for (int i = 0; i < groundPointsParent.childCount; i++)
		{
			Vector3 position = groundPointsParent.GetChild(i).position;
			if (embedCheck)
			{
				if (!OverlapsAnything(componentsInChildren, position))
				{
					return false;
				}
				continue;
			}
			RaycastHit val = HelperFunctions.LineCheck(position + Vector3.up * checkHeight, position + Vector3.down * checkRange, layerType, 0f, (QueryTriggerInteraction)1);
			if (!Object.op_Implicit((Object)(object)val.transform))
			{
				return false;
			}
			if (Vector3.Angle(Vector3.up, val.normal) > maxAngle)
			{
				return false;
			}
		}
		return true;
	}
}
