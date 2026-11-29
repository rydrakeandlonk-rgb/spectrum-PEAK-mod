using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Beetle : Mob
{
	public float bonkForce = 100f;

	public float bonkForceUp = 100f;

	public float bonkRange = 4f;

	public float ragdollTime = 2f;

	public Vector2 allBeetlesIgnoreAfterAttackTime;

	public Transform bonkPoint;

	public static Dictionary<Player, float> playersIgnoredUntil = new Dictionary<Player, float>();

	protected override void InflictAttack(Character character)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal)
		{
			character.Fall(ragdollTime);
			character.AddForceAtPosition(((Component)this).transform.forward * bonkForce + ((Component)this).transform.up * bonkForceUp, bonkPoint.position, bonkRange);
			float num = Random.Range(allBeetlesIgnoreAfterAttackTime.x, allBeetlesIgnoreAfterAttackTime.y);
			((MonoBehaviourPun)this).photonView.RPC("RPC_IgnorePlayerForTime", (RpcTarget)0, new object[2]
			{
				((MonoBehaviourPun)character).photonView.Owner,
				num
			});
		}
	}

	[PunRPC]
	public void RPC_IgnorePlayerForTime(Player player, float time)
	{
		IgnorePlayerForTime(player, time);
	}

	public void IgnorePlayerForTime(Player player, float time)
	{
		if (playersIgnoredUntil.ContainsKey(player))
		{
			playersIgnoredUntil[player] = Time.time + time;
		}
		else
		{
			playersIgnoredUntil.Add(player, Time.time + time);
		}
	}

	protected override bool TargetValid(Character target)
	{
		if (playersIgnoredUntil.TryGetValue(((MonoBehaviourPun)target).photonView.Owner, out var value) && Time.time < value)
		{
			return false;
		}
		return true;
	}
}
