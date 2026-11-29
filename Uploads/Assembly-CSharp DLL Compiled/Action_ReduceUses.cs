using System;
using Photon.Pun;
using UnityEngine;

public class Action_ReduceUses : ItemAction
{
	public bool consumeOnFullyUsed;

	public override void RunAction()
	{
		((MonoBehaviourPun)item).photonView.RPC("ReduceUsesRPC", (RpcTarget)0, Array.Empty<object>());
		if (Object.op_Implicit((Object)(object)character) && character.IsLocal)
		{
			OptionableIntItemData data = item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
			if (data.HasData && data.Value == 0 && consumeOnFullyUsed)
			{
				((MonoBehaviour)item).StartCoroutine(item.ConsumeDelayed());
			}
		}
	}

	[PunRPC]
	public void ReduceUsesRPC()
	{
		OptionableIntItemData data = item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		if (data.HasData && data.Value > 0)
		{
			data.Value--;
			if (item.totalUses > 0)
			{
				item.SetUseRemainingPercentage((float)data.Value / (float)item.totalUses);
			}
		}
	}
}
