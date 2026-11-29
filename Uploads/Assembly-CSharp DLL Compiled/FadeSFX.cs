using UnityEngine;

public class FadeSFX : MonoBehaviour
{
	public float f;

	private void Update()
	{
		AudioListener.volume = f;
	}
}
