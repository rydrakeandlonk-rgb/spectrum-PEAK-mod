using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class StupidRockPlacer : MonoBehaviour
{
	public List<GameObject> rocks;

	public Transform pieceRoot;

	public int amount = 10;

	public Transform rockParent;

	public List<GameObject> lastPlaced = new List<GameObject>();

	public Vector3 size
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return ExtSwizzle.xyz(((Component)this).transform.localScale);
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawWireCube(((Component)this).transform.position + size / 2f, size);
	}

	public void Clear()
	{
		if (Object.op_Implicit((Object)(object)rockParent))
		{
			ExtTransform.KillAllChildren(rockParent, true, false, true);
		}
	}

	private void Start()
	{
	}

	private void ValidatePool()
	{
		foreach (Transform item in (from t in ((Component)pieceRoot).GetComponentsInChildren<Transform>()
			where (Object)(object)t != (Object)(object)pieceRoot
			select t).ToList())
		{
			ExtGameObject.GetOrAddComponent<PutMeInWall>(((Component)item).gameObject);
			((Component)item).gameObject.layer = LayerMask.NameToLayer("Terrain");
			PExt.DirtyObj((Object)(object)((Component)item).gameObject);
		}
	}

	public void Go()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		rockParent = null;
		rockParent = ((Component)this).transform.parent.Find("Rocks: " + ((Object)((Component)this).gameObject).name);
		if (!Object.op_Implicit((Object)(object)rockParent))
		{
			rockParent = new GameObject("Rocks: " + ((Object)((Component)this).gameObject).name).transform;
			rockParent.SetParent(((Component)this).transform.parent);
		}
		rockParent.SetSiblingIndex(((Component)this).transform.GetSiblingIndex() + 1);
		rocks = (from x in ((Component)pieceRoot).GetComponentsInChildren<PutMeInWall>()
			select ((Component)x).gameObject).ToList();
		lastPlaced = new List<GameObject>();
		int num = 0;
		PutMeInWall putMeInWall = default;
		for (int num2 = 0; num2 < amount || num > amount * 10; num2++)
		{
			num++;
			Vector3 startCast = ((Component)this).transform.position + new Vector3(ExtDataTypes.Rand(size.x), ExtDataTypes.Rand(size.y), 0f);
			GameObject random = ListExtensions.GetRandom<GameObject>(rocks);
			Nullable wallPosition = random.GetComponent<PutMeInWall>().GetWallPosition(startCast, ((Component)this).transform.localScale.z);
			if (!wallPosition.HasValue)
			{
				num2--;
				continue;
			}
			GameObject val = Object.Instantiate<GameObject>(random, wallPosition.Value, ExtQuaternion.RandomRotation());
			val.transform.SetParent(rockParent);
			if (!val.TryGetComponent<PutMeInWall>(ref putMeInWall))
			{
				putMeInWall = val.AddComponent<PutMeInWall>();
			}
			((Component)putMeInWall).gameObject.SetActive(true);
			lastPlaced.Add(val);
			putMeInWall.RandomScale();
			Physics.SyncTransforms();
			PExt.DirtyObj((Object)(object)val);
		}
	}

	public void RemoveLastPlaced()
	{
		foreach (GameObject item in lastPlaced)
		{
			_ = (Object)(object)item == (Object)null;
		}
		lastPlaced = new List<GameObject>();
	}

	private void Update()
	{
	}
}
