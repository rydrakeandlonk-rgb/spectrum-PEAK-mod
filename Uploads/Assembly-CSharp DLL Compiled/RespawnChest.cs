using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class RespawnChest : Luggage, IInteractible
{
	public GameObject skeleton;

	public Segment SegmentNumber { get; set; }

	public bool IsSpent => state == LuggageState.Open;

	public Vector3 RandomRevivePoint
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position + ((Component)this).transform.up * 5f + Random.Range(1f, 2f) * Random.onUnitSphere;
		}
	}

	public event Action<RespawnChest> ReviveUsed;

	public override string GetInteractionText()
	{
		if (Character.PlayerIsDeadOrDown())
		{
			return LocalizedText.GetText("REVIVESCOUTS");
		}
		return LocalizedText.GetText("TOUCH");
	}

	private void DebugSpawn()
	{
		SpawnItems(GetSpawnSpots());
	}

	public override void Interact(Character interactor)
	{
	}

	public override void Interact_CastFinished(Character interactor)
	{
		base.Interact_CastFinished(interactor);
		GlobalEvents.TriggerRespawnChestOpened(this, interactor);
	}

	public override List<PhotonView> SpawnItems(List<Transform> spawnSpots)
	{
		List<PhotonView> list = new List<PhotonView>();
		if (!PhotonNetwork.IsMasterClient)
		{
			return list;
		}
		if (this.HasSpawnTracking(out var tracker) && tracker.HasSpawnHistory)
		{
			return tracker.SpawnAndTrackFromItemHistory();
		}
		if (Ascents.canReviveDead && Character.PlayerIsDeadOrDown())
		{
			((MonoBehaviourPun)this).photonView.RPC("RemoveSkeletonRPC", (RpcTarget)3, Array.Empty<object>());
			RespawnAllPlayersHere();
		}
		else
		{
			list = base.SpawnItems(spawnSpots);
			tracker.TrackSpawnedItems(list);
		}
		return list;
	}

	public void Break()
	{
		((MonoBehaviourPun)this).photonView.RPC("OpenLuggageRPC", (RpcTarget)3, new object[1] { false });
	}

	[PunRPC]
	private void RemoveSkeletonRPC()
	{
		skeleton.SetActive(false);
	}

	private void RespawnAllPlayersHere()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		ReviveUsed?.Invoke(this);
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (allCharacter.data.dead || allCharacter.data.fullyPassedOut)
			{
				((MonoBehaviourPun)allCharacter).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
				{
					RandomRevivePoint,
					true,
					(int)SegmentNumber
				});
			}
		}
	}

	public new bool IsInteractible(Character interactor)
	{
		if (state == LuggageState.Closed)
		{
			return true;
		}
		return false;
	}
}
