using System;
using System.Collections.Generic;
using UnityEngine;

public class ConstructablePreview : MonoBehaviour
{
	[Serializable]
	public class ConstructablePreviewAvoidanceSphere
	{
		public Vector3 position;

		public float radius;

		public HelperFunctions.LayerType layerType;
	}

	public GameObject enableIfValid;

	public GameObject enableIfInvalid;

	public List<ConstructablePreviewAvoidanceSphere> avoidanceSpheres;

	public void SetValid(bool valid)
	{
		enableIfValid.SetActive(valid);
		enableIfInvalid.SetActive(!valid);
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		foreach (ConstructablePreviewAvoidanceSphere avoidanceSphere in avoidanceSpheres)
		{
			Gizmos.DrawWireSphere(((Component)this).transform.TransformPoint(avoidanceSphere.position), avoidanceSphere.radius);
		}
	}

	public bool CollisionValid()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConstructablePreviewAvoidanceSphere avoidanceSphere in avoidanceSpheres)
		{
			if (Physics.CheckSphere(((Component)this).transform.TransformPoint(avoidanceSphere.position), avoidanceSphere.radius, LayerMask.op_Implicit(HelperFunctions.GetMask(avoidanceSphere.layerType)), (QueryTriggerInteraction)1))
			{
				return false;
			}
		}
		return true;
	}
}
