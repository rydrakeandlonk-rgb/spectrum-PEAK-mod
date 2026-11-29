using UnityEngine;

public class AnimationVFX : MonoBehaviour
{
	public ParticleSystem[] vfx;

	public void PlayVFX(int x)
	{
		vfx[x].Play();
	}
}
