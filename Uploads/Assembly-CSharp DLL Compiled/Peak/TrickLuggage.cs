using UnityEngine;

namespace Peak;

public class TrickLuggage : MonoBehaviour
{
	public float timeToDisable = 10f;

	public StatusField statusField;

	private float timer;

	public SFX_Instance openSFX;

	public AudioSource loopSFX;

	private void OnEnable()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		timer = 0f;
		openSFX.Play(((Component)this).transform.position);
		loopSFX.Play();
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer > timeToDisable)
		{
			((Behaviour)statusField).enabled = false;
			loopSFX.Stop();
			((Behaviour)this).enabled = false;
		}
	}
}
