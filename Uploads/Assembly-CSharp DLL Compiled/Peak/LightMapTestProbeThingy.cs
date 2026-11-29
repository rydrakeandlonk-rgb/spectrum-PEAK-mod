using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class LightMapTestProbeThingy : MonoBehaviour
{
	public float populateDistance = 30f;

	public float distanceBetweenProbes = 10f;

	public List<Vector3> spots;

	public List<float> samples;

	public void PopulateArea()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		spots = new List<Vector3>();
		samples = new List<float>();
		for (float num = 0f - populateDistance; num <= populateDistance; num += distanceBetweenProbes)
		{
			for (float num2 = 0f - populateDistance; num2 <= populateDistance; num2 += distanceBetweenProbes)
			{
				for (float num3 = 0f - populateDistance; num3 <= populateDistance; num3 += distanceBetweenProbes)
				{
					Vector3 val = ((Component)this).transform.position + new Vector3(num, num2, num3);
					spots.Add(val);
					samples.Add(LightVolume.Instance().SamplePositionAlpha(val, false));
				}
			}
		}
	}

	public void Clear()
	{
		spots = new List<Vector3>();
		samples = new List<float>();
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)LightVolume.Instance() == (Object)null)
		{
			Gizmos.color = Color.black;
			return;
		}
		for (int i = 0; i < spots.Count; i++)
		{
			float num = samples[i];
			Gizmos.color = Color.Lerp(Color.red, Color.yellow, num);
			Gizmos.DrawSphere(spots[i], 1f);
		}
	}
}
