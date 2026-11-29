using System.Collections.Generic;
using UnityEngine;

public class Action_WarpRandomly : ItemAction
{
	public float minimumDistance = 12f;

	public bool restoreUsesOnFailure = true;

	public List<Vector3> unvalidatedPoints = new List<Vector3>();

	public List<Vector3> validatedPoints = new List<Vector3>();

	public float minRaycastRelativeStartY;

	public float maxRaycastRelativeStartY;

	public float minRaycastStartX;

	public float maxRaycastStartX;

	public float raycastRelativeStartZ;

	public float minDistanceFromCharacter = 30f;

	private Vector3 raycastDirectionVector;

	private RaycastHit cachedHit;

	private void Awake()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		raycastDirectionVector = new Vector3(0f, -1f, 1f);
	}

	private void TryFindNewPotentialSpot()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		float num = Random.Range(minRaycastStartX, maxRaycastStartX);
		float num2 = ((Component)this).transform.position.y + Random.Range(minRaycastRelativeStartY, maxRaycastRelativeStartY);
		float num3 = ((Component)this).transform.position.z + raycastRelativeStartZ;
		if (Physics.Raycast(new Vector3(num, num2, num3), raycastDirectionVector, ref cachedHit, 999f, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)))
		{
			unvalidatedPoints.Add(cachedHit.point);
		}
	}

	private void ValidateRecentPoints(int numberToValidate = 1)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < numberToValidate; i++)
		{
			if (unvalidatedPoints.Count == 0)
			{
				break;
			}
			Vector3 point = unvalidatedPoints[0];
			if (ValidatePoint(point))
			{
				validatedPoints.Add(unvalidatedPoints[0]);
			}
			unvalidatedPoints.RemoveAt(0);
		}
	}

	private bool ValidatePoint(Vector3 point)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(point, ((Component)this).transform.position) < minDistanceFromCharacter)
		{
			return false;
		}
		return true;
	}
}
