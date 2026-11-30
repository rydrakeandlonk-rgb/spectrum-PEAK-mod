using Photon.Pun;
using UnityEngine;

public class SpiderTrigger : MonoBehaviour
{
	public Spider spider;

	public void OnTriggerEnter(Collider other)
	{
		if (!((Object)(object)other.attachedRigidbody == (Object)null) && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal && !character.refs.afflictions.isStruggling)
		{
			spider.GrabCharacter(((MonoBehaviourPun)character).photonView);
		}
	}

	public void Bonk()
	{
		spider.Bonk();
	}
}
