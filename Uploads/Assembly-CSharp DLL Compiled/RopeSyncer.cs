using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

public class RopeSyncer : PhotonBinaryStreamSerializer<RopeSyncData>
{
	public Rope rope;

	public Optionable<float> startSyncTime = Optionable<float>.None;

	private int syncIndex;

	private bool updateVisualizerManually;

	protected override void Awake()
	{
		if (!Object.op_Implicit((Object)(object)rope))
		{
			rope = ((Component)this).GetComponent<Rope>();
		}
	}

	public override RopeSyncData GetDataToWrite()
	{
		RopeSyncData syncData = rope.GetSyncData();
		syncData.updateVisualizerManually = updateVisualizerManually;
		return syncData;
	}

	public override void OnDataReceived(RopeSyncData data)
	{
		base.OnDataReceived(data);
		rope.SetSyncData(data);
	}

	public override bool ShouldSendData()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (rope.isClimbable && startSyncTime.IsNone)
		{
			startSyncTime = Optionable<float>.Some(Time.realtimeSinceStartup);
		}
		List<Transform> ropeSegments = rope.GetRopeSegments();
		if (ropeSegments.Count == 0)
		{
			return false;
		}
		Vector3 position = ropeSegments[0].position;
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		if (allPlayerCharacters.Count == 0)
		{
			return false;
		}
		float num = float.MaxValue;
		foreach (Character item in allPlayerCharacters)
		{
			float num2 = Vector3.Distance(item.Center, position);
			num = Mathf.Min(num, num2);
		}
		if (num > 100f)
		{
			return false;
		}
		if (startSyncTime.IsSome && Time.realtimeSinceStartup - startSyncTime.Value > 60f)
		{
			updateVisualizerManually = true;
			syncIndex++;
			if (syncIndex < 600)
			{
				return false;
			}
			syncIndex = 0;
		}
		return !rope.creatorLeft;
	}

	public RopeSyncer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
