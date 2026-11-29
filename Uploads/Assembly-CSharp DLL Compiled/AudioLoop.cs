using UnityEngine;

public class AudioLoop : MonoBehaviour
{
	public AudioSource loop;

	public float volume;

	public float pitch = 1f;

	private void Update()
	{
		float num = 2f * Time.deltaTime;
		if (!Mathf.Approximately(loop.volume, volume))
		{
			loop.volume = Mathf.Lerp(loop.volume, volume, num);
		}
		if (!Mathf.Approximately(loop.pitch, pitch))
		{
			loop.pitch = Mathf.Lerp(loop.pitch, pitch, num);
		}
	}
}
