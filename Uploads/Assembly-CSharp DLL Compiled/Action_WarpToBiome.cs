using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Action_WarpToBiome : ItemAction
{
	public Segment segmentToWarpTo;

	public override void RunAction()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		item.overrideUsability = Optionable<bool>.Some(false);
		((MonoBehaviourPun)this).photonView.RPC("RPC_Warp", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPC_Warp()
	{
		if (segmentToWarpTo == Segment.Void)
		{
			if (!Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) || !Singleton<MapHandler>.Instance.inNadir)
			{
				if (((MonoBehaviourPun)this).photonView.IsMine)
				{
					RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadWithoutDisablingQueue(LoadingScreen.LoadingScreenType.WhiteInstant, null, MapHandler.GoToVoidRoutine());
				}
				else
				{
					RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadWithoutDisablingQueue(LoadingScreen.LoadingScreenType.White, null, MapHandler.GoToVoidRoutine());
				}
			}
		}
		else if (PhotonNetwork.IsMasterClient)
		{
			MapHandler.JumpToSegment(segmentToWarpTo);
		}
	}

	public void DeleteMe()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)this != (Object)null)
		{
			if ((Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
			{
				Player.localPlayer.EmptySlot(Character.localCharacter.refs.items.currentSelectedSlot);
				Character.localCharacter.refs.afflictions.UpdateWeight();
			}
			item.ClearDataFromBackpack();
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
	}
}
