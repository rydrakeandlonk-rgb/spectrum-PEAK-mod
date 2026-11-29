using UnityEngine;

namespace Peak;

public class RocketFX : MonoBehaviour
{
	public ParticleSystem litVFX;

	public ParticleSystem fireVFX;

	public GameObject litSFX;

	public GameObject fireSFX;

	public Animator anim;

	public void RocketLight(float normalizedTime = 0f)
	{
		litVFX.Play();
		litSFX.SetActive(true);
		anim.Play("Light", 0, normalizedTime);
	}

	public void RocketFire()
	{
		litSFX.SetActive(false);
		fireVFX.Play();
		fireSFX.SetActive(true);
	}

	public void RocketExtinguish()
	{
		fireVFX.Stop();
		fireSFX.SetActive(false);
	}
}
