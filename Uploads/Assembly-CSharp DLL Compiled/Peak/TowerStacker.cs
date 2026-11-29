using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Peak;

public class TowerStacker : LevelGenStep
{
	public List<GameObject> parts;

	public int stackHeight = 6;

	public float offset;

	public Vector3 direction;

	public List<GameObject> stack;

	public void ExecuteRoutine()
	{
		IEnumerator enumerator = Execute();
		((MonoBehaviour)this).StartCoroutine(enumerator);
	}

	public override void ExecuteImmediately()
	{
		ExecuteRoutine();
	}

	public override IEnumerator Execute()
	{
		Clear();
		List<GameObject> shuffledParts = parts.OrderBy((GameObject x) => Random.value).ToList();
		for (int i = 0; i < stackHeight; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(shuffledParts[(int)Mathf.Repeat((float)i, (float)shuffledParts.Count)], ((Component)this).transform);
			val.transform.position = ((Component)this).transform.position + direction * offset * (float)i;
			val.transform.Rotate(Vector3.up, Random.value * 360f);
			LevelGenStep[] componentsInChildren = val.GetComponentsInChildren<LevelGenStep>();
			stack.Add(val);
			if (componentsInChildren.Length != 0)
			{
				LevelGenStep[] array = componentsInChildren;
				foreach (LevelGenStep levelGenStep in array)
				{
					IEnumerator stepExecution = levelGenStep.Execute();
					while (stepExecution.MoveNext())
					{
						yield return null;
					}
				}
			}
			yield return null;
		}
		foreach (GameObject item in stack)
		{
			_ = item;
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawLine(((Component)this).transform.position, ((Component)this).transform.position + direction * offset);
		Gizmos.DrawWireSphere(((Component)this).transform.position + direction * offset, 2f);
	}

	public override void Clear()
	{
		delete();
	}

	public void delete()
	{
		for (int num = stack.Count - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)stack[num]);
		}
		stack.Clear();
	}
}
