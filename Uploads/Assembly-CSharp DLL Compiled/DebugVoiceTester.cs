using UnityEngine;

public class DebugVoiceTester : MonoBehaviour
{
	public AudioSource audioSource;

	private void Start()
	{
		audioSource.clip = Microphone.Start(Microphone.devices[0], true, 10, 44100);
		audioSource.loop = true;
		while (Microphone.GetPosition((string)null) <= 0)
		{
		}
		audioSource.Play();
	}

	private void Update()
	{
	}
}
