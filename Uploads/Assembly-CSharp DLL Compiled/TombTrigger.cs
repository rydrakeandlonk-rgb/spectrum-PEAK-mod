using UnityEngine;
using Zorro.Core;

public class TombTrigger : MonoBehaviour
{
	private bool triggered;

	private void OnTriggerEnter(Collider other)
	{
		if (CharacterRagdoll.TryGetCharacterFromCollider(other, out var character))
		{
			if ((Object)(object)character == (Object)(object)Character.localCharacter && !triggered)
			{
				TriggerTomb();
			}
			if ((Object)(object)character == (Object)(object)Character.localCharacter && Object.op_Implicit((Object)(object)((Component)Character.localCharacter).GetComponent<CharacterAnimations>()) && Object.op_Implicit((Object)(object)((Component)Character.localCharacter).GetComponent<CharacterAnimations>().ambienceAudio))
			{
				((Component)Character.localCharacter).GetComponent<CharacterAnimations>().ambienceAudio.inTomb = true;
			}
		}
	}

	private void TriggerTomb()
	{
		triggered = true;
		GUIManager.instance.SetHeroTitle(Singleton<MountainProgressHandler>.Instance.tombProgressPoint.localizedTitle, Singleton<MountainProgressHandler>.Instance.tombProgressPoint.clip);
	}
}
