using UnityEngine;
using UnityEngine.Rendering;

public class PassOutPost : MonoBehaviour
{
	private Volume vol;

	private void Start()
	{
		vol = ((Component)this).GetComponent<Volume>();
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			((Behaviour)vol).enabled = vol.weight > 0.0001f;
			if (Character.localCharacter.data.fullyPassedOut)
			{
				vol.weight = 0f;
			}
			else
			{
				vol.weight = Character.localCharacter.data.passOutValue;
			}
		}
	}
}
