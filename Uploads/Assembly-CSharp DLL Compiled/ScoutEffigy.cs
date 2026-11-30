using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class ScoutEffigy : Constructable
{
	protected override void Update()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)item.holderCharacter))
		{
			if (!Character.PlayerIsDeadOrDown())
			{
				item.overrideUsability = Optionable<bool>.Some(false);
			}
			else
			{
				item.overrideUsability = Optionable<bool>.None;
			}
		}
		base.Update();
	}

	public override GameObject FinishConstruction()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (!constructing)
		{
			return null;
		}
		if ((Object)(object)currentPreview == (Object)null)
		{
			return null;
		}
		List<Character> list = new List<Character>();
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (allCharacter.data.dead || allCharacter.data.fullyPassedOut)
			{
				list.Add(allCharacter);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		((MonoBehaviourPun)list.RandomSelection((Character c) => 1)).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
		{
			currentConstructHit.point + Vector3.up * 1f,
			false,
			-1
		});
		if (Object.op_Implicit((Object)(object)Singleton<AchievementManager>.Instance))
		{
			Singleton<AchievementManager>.Instance.AddToRunBasedInt(RUNBASEDVALUETYPE.ScoutsResurrected, 1);
		}
		return null;
	}
}
