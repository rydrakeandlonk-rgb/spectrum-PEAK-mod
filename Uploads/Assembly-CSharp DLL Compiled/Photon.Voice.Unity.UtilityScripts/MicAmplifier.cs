using UnityEngine;

namespace Photon.Voice.Unity.UtilityScripts;

[RequireComponent(typeof(Recorder))]
public class MicAmplifier : VoiceComponent
{
	private MicrophoneValue m_microphoneValue;

	private void OnEnable()
	{
		if (m_microphoneValue != null)
		{
			m_microphoneValue.Disabled = false;
		}
	}

	private void OnDisable()
	{
		if (m_microphoneValue != null)
		{
			m_microphoneValue.Disabled = true;
		}
	}

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams p)
	{
		if (p.Voice is LocalVoiceAudioShort)
		{
			LocalVoice voice = p.Voice;
			LocalVoice obj = ((voice is LocalVoiceAudioShort) ? voice : null);
			m_microphoneValue = new MicrophoneValue(p.AudioDesc.SamplingRate);
			((LocalVoiceFramed<short>)(object)obj).AddPostProcessor(new IProcessor<short>[1] { m_microphoneValue });
		}
	}
}
