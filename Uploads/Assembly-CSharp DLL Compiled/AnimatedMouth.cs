using System;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;
using Zorro.Settings;

public class AnimatedMouth : MonoBehaviour
{
	public AnimationCurve decibelToAmountCurve = AnimationCurve.EaseInOut(-80f, 0f, 12f, 1f);

	public bool isSpeaking;

	public AudioSource audioSource;

	[FormerlySerializedAs("amplitude")]
	[Range(0f, 1f)]
	public float volume;

	[FormerlySerializedAs("amplitudeHighest")]
	public float amplitudePeakLimiter;

	public float minAmplitudeThreshold = 0.5f;

	public float amplitudeHighestDecay = 0.01f;

	public float amplitudeSmoothing = 0.2f;

	public float talkThreshold = 0.1f;

	[SerializeField]
	private float localNoiseGate = 0.025f;

	public float amplitudeMult;

	[HideInInspector]
	public int amplitudeIndex;

	[FormerlySerializedAs("textures")]
	[Header("Mouth Cards")]
	public Texture2D[] mouthTextures;

	public Renderer mouthRenderer;

	public Character character;

	public bool isGhost;

	private float volumePeak;

	private PushToTalkSetting pushToTalkSetting;

	private float[] m_lastSentLocalBuffer;

	private float[] outgoingAudio = new float[128];

	private bool checkedAudioSource;

	public CharacterVoiceHandler VoiceHandler { get; set; }

	public float NormalizedAmplitude => Mathf.Clamp01(volumePeak * amplitudeMult);

	private void Start()
	{
		amplitudePeakLimiter = minAmplitudeThreshold;
		pushToTalkSetting = GameHandler.Instance.SettingsHandler.GetSetting<PushToTalkSetting>();
		if (isGhost)
		{
			character = ((Component)audioSource).GetComponentInParent<Character>();
			VoiceHandler = ((Component)audioSource).GetComponent<CharacterVoiceHandler>();
		}
		else
		{
			character = ((Component)this).GetComponent<Character>();
			VoiceHandler = ((Component)this).GetComponentInChildren<CharacterVoiceHandler>();
		}
		if (!isGhost && (Object)(object)character != (Object)null && character.IsLocal)
		{
			Singleton<MicrophoneRelay>.Instance.RegisterMicListener((Action<float[]>)OnGetMic);
		}
	}

	private void OnDestroy()
	{
		if (!isGhost && (Object)(object)character != (Object)null && character.IsLocal && Object.op_Implicit((Object)(object)Singleton<MicrophoneRelay>.Instance))
		{
			Singleton<MicrophoneRelay>.Instance.UnregisterMicListener((Action<float[]>)OnGetMic);
		}
	}

	public void OnGetMic(float[] buffer)
	{
		m_lastSentLocalBuffer = buffer;
	}

	private void Update()
	{
		if (m_lastSentLocalBuffer != null)
		{
			outgoingAudio = m_lastSentLocalBuffer;
		}
		ProcessMicData(outgoingAudio);
	}

	private float MicrophoneLevelMax(float[] data)
	{
		float num = 0f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = data[i];
			if (!(num2 < localNoiseGate))
			{
				float num3 = num2 * num2;
				if (num < num3)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	public static float MicrophoneLevelMaxDecibels(float level)
	{
		return 20f * Mathf.Log10(Mathf.Abs(level) + float.Epsilon);
	}

	private void ProcessMicData(float[] buffer)
	{
		if (Object.op_Implicit((Object)(object)audioSource) && (isGhost || !((Object)(object)character != (Object)null) || (!character.data.dead && !character.data.passedOut)) && (character.IsLocal || !((Object)(object)VoiceHandler == (Object)null)))
		{
			float level = (character.IsLocal ? MicrophoneLevelMax(buffer) : VoiceHandler.LastReadSquaredMax);
			if (!character.IsLocal)
			{
				m_lastSentLocalBuffer = VoiceHandler.LastAudioBuffer;
			}
			float num = MicrophoneLevelMaxDecibels(level);
			if ((Object)(object)character != (Object)null && character.IsLocal && ((((EnumSetting<PushToTalkSetting.PushToTalkType>)pushToTalkSetting).Value == PushToTalkSetting.PushToTalkType.PushToTalk && !character.input.pushToTalkPressed) || (((EnumSetting<PushToTalkSetting.PushToTalkType>)pushToTalkSetting).Value == PushToTalkSetting.PushToTalkType.PushToMute && character.input.pushToTalkPressed)))
			{
				num = -80f;
			}
			float num2 = decibelToAmountCurve.Evaluate(num);
			if (num2 > amplitudePeakLimiter)
			{
				amplitudePeakLimiter = num2;
			}
			if (amplitudePeakLimiter > minAmplitudeThreshold)
			{
				amplitudePeakLimiter -= amplitudeHighestDecay * Time.deltaTime;
				amplitudePeakLimiter = Mathf.Max(amplitudePeakLimiter, minAmplitudeThreshold);
			}
			volume = num2 / amplitudePeakLimiter;
			if (volume > volumePeak)
			{
				volumePeak = Mathf.Lerp(volumePeak, volume, Time.deltaTime * amplitudeSmoothing);
			}
			else
			{
				volumePeak = Mathf.Lerp(volumePeak, 0f, Time.deltaTime * amplitudeSmoothing);
			}
			if (volumePeak > talkThreshold)
			{
				mouthRenderer.material.SetInt("_UseTalkSprites", 1);
				isSpeaking = true;
			}
			else
			{
				isSpeaking = false;
				mouthRenderer.material.SetInt("_UseTalkSprites", 0);
			}
			amplitudeIndex = (int)(NormalizedAmplitude * (float)(mouthTextures.Length - 1));
			mouthRenderer.material.SetTexture("_TalkSprite", (Texture)(object)mouthTextures[amplitudeIndex]);
		}
	}
}
