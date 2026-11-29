using UnityEngine;

namespace Peak;

public class EnvironmentLoopHelper : MonoBehaviour
{
	public AudioSource[] loops;

	private void Update()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(((Component)MainCamera.instance).transform.position, ((Component)this).transform.position);
		AudioSource[] array = loops;
		foreach (AudioSource val in array)
		{
			if (val.isPlaying)
			{
				if (num > val.maxDistance)
				{
					val.Pause();
				}
			}
			else if (num < val.maxDistance)
			{
				val.Play();
			}
		}
	}
}
