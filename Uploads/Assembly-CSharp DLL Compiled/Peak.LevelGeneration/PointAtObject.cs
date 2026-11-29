using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using pworld.Scripts.Extensions;

namespace Peak.LevelGeneration;

public class PointAtObject : MonoBehaviour, ILevelGenFinalizer
{
	[SerializeField]
	private Transform[] objectParents;

	public void OnLevelGenFinished()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		List<Transform> list = new List<Transform>();
		Transform[] array = objectParents;
		foreach (Transform source in array)
		{
			list.AddRange(((IEnumerable)source).Cast<Transform>());
		}
		foreach (Transform item in ((Component)this).transform)
		{
			Transform child = item;
			Vector3 position = ExtCollections.FindClosest(list.Where((Transform t) => (Object)(object)t != (Object)(object)child).ToList(), child.position).position;
			Vector3 val = new Vector3(position.x, child.position.y, position.z);
			child.LookAt(val, Vector3.up);
		}
	}
}
