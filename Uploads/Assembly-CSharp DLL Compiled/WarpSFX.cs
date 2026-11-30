using UnityEngine;
using UnityEngine.Rendering;

public class WarpSFX : MonoBehaviour
{
	public Volume vol;

	public AudioSource warpSFX;

	private void Update()
	{
		warpSFX.volume = vol.weight / 2f;
		warpSFX.pitch = 1f + vol.weight * 2f;
	}
}
