using UnityEngine;
using UnityEngine.Audio;

public class ReverbMix : MonoBehaviour
{
	public AudioMixerGroup audioMixerGroup;

	private float startReverbStrength;

	public float reverbStrength;

	private void Start()
	{
		audioMixerGroup.audioMixer.GetFloat("EffectsStrength", ref startReverbStrength);
		audioMixerGroup.audioMixer.SetFloat("EffectsStrength", reverbStrength);
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
		audioMixerGroup.audioMixer.SetFloat("EffectsStrength", startReverbStrength);
	}
}
