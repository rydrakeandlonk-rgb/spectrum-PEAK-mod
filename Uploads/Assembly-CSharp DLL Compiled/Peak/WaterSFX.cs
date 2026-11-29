using UnityEngine;

namespace Peak;

public class WaterSFX : MonoBehaviour
{
	public SFX_PlayOneShot playOneShot;

	public Character character;

	public void OnEnable()
	{
		if (character.data.isInWater)
		{
			playOneShot.Play();
		}
	}
}
