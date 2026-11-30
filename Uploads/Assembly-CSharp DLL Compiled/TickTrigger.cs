using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class TickTrigger : MonoBehaviour
{
	public float tickChance = 0.01f;

	private bool attachedBug;

	private void Start()
	{
		if (Random.value > tickChance)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (attachedBug || !CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) || !character.IsLocal)
		{
			return;
		}
		foreach (KeyValuePair<Bugfix, Character> allAttachedBug in Bugfix.AllAttachedBugs)
		{
			if ((Object)(object)allAttachedBug.Value == (Object)(object)character)
			{
				return;
			}
		}
		PhotonNetwork.Instantiate("BugfixOnYou", Vector3.zero, Quaternion.identity, (byte)0, (object[])null).GetComponent<Bugfix>().AttachBug(((MonoBehaviourPun)character).photonView.ViewID);
		attachedBug = true;
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
