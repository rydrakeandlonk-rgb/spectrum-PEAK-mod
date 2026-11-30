using UnityEngine;

public class TombCheck : MonoBehaviour
{
	private Character character;

	private Animator anim;

	private void Start()
	{
		anim = ((Component)this).GetComponent<Animator>();
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)character))
		{
			character = Character.localCharacter;
		}
		if (Object.op_Implicit((Object)(object)character) && Object.op_Implicit((Object)(object)character.refs.animations) && Object.op_Implicit((Object)(object)character.refs.animations.ambienceAudio))
		{
			if (character.refs.animations.ambienceAudio.inTomb)
			{
				anim.SetBool("Tomb", true);
			}
			else
			{
				anim.SetBool("Tomb", false);
			}
		}
	}
}
