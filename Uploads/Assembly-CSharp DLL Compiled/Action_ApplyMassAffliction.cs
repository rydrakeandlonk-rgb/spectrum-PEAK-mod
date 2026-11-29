using System.Collections.Generic;
using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;

public class Action_ApplyMassAffliction : Action_ApplyAffliction
{
	public float radius;

	public bool ignoreCaster;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, radius);
	}

	public override void RunAction()
	{
		if (affliction != null)
		{
			((MonoBehaviourPun)item).photonView.RPC("TryAddAfflictionToLocalCharacter", (RpcTarget)0, new object[1] { false });
		}
	}

	public List<Character> RunActionForcedFromClient()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<Character> list = new List<Character>();
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (Vector3.Distance(allCharacter.Center, ((Component)this).transform.position) <= radius)
			{
				list.Add(allCharacter);
				((MonoBehaviourPun)item).photonView.RPC("TryAddAfflictionToLocalCharacter", ((MonoBehaviourPun)allCharacter).photonView.Owner, new object[1] { true });
			}
		}
		return list;
	}

	[PunRPC]
	public void TryAddAfflictionToLocalCharacter(bool force)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if ((ignoreCaster && (Object)(object)item.holderCharacter == (Object)(object)Character.localCharacter) || (!force && !(Vector3.Distance(Character.localCharacter.Center, ((Component)this).transform.position) <= radius)))
		{
			return;
		}
		Character.localCharacter.refs.afflictions.AddAffliction(base.affliction);
		if (extraAfflictions != null)
		{
			Affliction[] array = extraAfflictions;
			foreach (Affliction affliction in array)
			{
				Character.localCharacter.refs.afflictions.AddAffliction(affliction);
			}
		}
	}
}
