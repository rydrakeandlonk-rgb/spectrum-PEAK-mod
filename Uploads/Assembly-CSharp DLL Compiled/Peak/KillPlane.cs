using Photon.Pun;
using UnityEngine;

namespace Peak;

public class KillPlane : MonoBehaviourPun
{
	public bool petrify;

	private void OnCollisionStay(Collision other)
	{
		if (CharacterRagdoll.TryGetCharacterFromCollider(other.collider, out var character) && character.IsLocal)
		{
			if (petrify)
			{
				character.data.SetPetrify(100);
			}
			character.DieInstantly();
		}
	}
}
