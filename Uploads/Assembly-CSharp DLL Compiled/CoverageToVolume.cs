using UnityEngine;

public class CoverageToVolume : MonoBehaviour
{
	public float mod;

	public AudioSource sound;

	public AmbienceAudio aM;

	public float max = 0.1f;

	public float mid = 0.05f;

	public float min = 0.025f;

	private float vol;

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)aM) && Object.op_Implicit((Object)(object)sound))
		{
			if (aM.obstruction <= 0.6f)
			{
				vol = max;
			}
			if (aM.obstruction > 0.6f)
			{
				vol = mid;
			}
			if (aM.obstruction >= 0.8f)
			{
				vol = min;
			}
			sound.volume = Mathf.Lerp(sound.volume, vol * mod, 0.5f * Time.deltaTime);
		}
	}
}
