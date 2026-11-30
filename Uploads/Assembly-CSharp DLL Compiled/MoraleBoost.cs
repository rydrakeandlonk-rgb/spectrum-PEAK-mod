using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class MoraleBoost
{
	public static bool SpawnMoraleBoost(Vector3 origin, float radius, float baselineStaminaBoost, float staminaBoostPerAdditionalScout, bool sendToAll = false, int minScouts = 1)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<Character> list = new List<Character>();
		for (int i = 0; i < Character.AllCharacters.Count; i++)
		{
			Character character = Character.AllCharacters[i];
			if (radius == -1f || Vector3.Distance(character.Center, origin) <= radius)
			{
				list.Add(character);
			}
		}
		if (list.Count < minScouts)
		{
			return false;
		}
		foreach (Character item in list)
		{
			if (sendToAll)
			{
				((MonoBehaviourPun)item).photonView.RPC("MoraleBoost", (RpcTarget)0, new object[2] { baselineStaminaBoost, list.Count });
			}
			else
			{
				item.MoraleBoost(baselineStaminaBoost, list.Count);
			}
		}
		return true;
	}
}
