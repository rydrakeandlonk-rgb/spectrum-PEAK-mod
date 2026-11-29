using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Action_WarpToRandomPlayer : ItemAction
{
	public float minimumDistance = 12f;

	public bool restoreUsesOnFailure = true;

	public SFX_Instance[] warpSFX;

	public override void RunAction()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < warpSFX.Length; i++)
		{
			warpSFX[i].Play();
		}
		List<Character> list = new List<Character>();
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!((Object)(object)allCharacter == (Object)(object)character) && !allCharacter.data.dead && Vector3.Distance(character.Center, allCharacter.Center) > minimumDistance)
			{
				list.Add(allCharacter);
			}
		}
		if (list.Count == 0 && restoreUsesOnFailure)
		{
			((MonoBehaviourPun)item).photonView.RPC("IncreaseUsesRPC", (RpcTarget)0, Array.Empty<object>());
			return;
		}
		Vector3 center = list.RandomSelection((Character c) => 1).Center;
		((MonoBehaviourPun)character).photonView.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2] { center, true });
	}

	[PunRPC]
	public void IncreaseUsesRPC()
	{
		OptionableIntItemData data = item.GetData<OptionableIntItemData>(DataEntryKey.ItemUses);
		if (data.HasData && data.Value != -1)
		{
			data.Value++;
			if (item.totalUses > 0)
			{
				item.SetUseRemainingPercentage((float)data.Value / (float)item.totalUses);
			}
		}
	}
}
