using System;
using System.Collections;
using Peak;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice;
using Photon.Voice.Unity;
using Portningsbolaget.Platforms;
using UnityEngine;
using UnityEngine.Audio;
using Zorro.Core;
using Zorro.Settings;

public class CharacterVoiceHandler : MonoBehaviour
{
	private Character m_character;

	[SerializeField]
	private AudioMixer m_mixer;

	private AudioListener _audioListener;

	public VoiceObscuranceFilter voiceObscuranceFilter;

	[SerializeField]
	private AudioMixerGroup m_mixerGroup1;

	[SerializeField]
	private AudioMixerGroup m_mixerGroup2;

	[SerializeField]
	private AudioMixerGroup m_mixerGroup3;

	[SerializeField]
	private AudioMixerGroup m_mixerGroup4;

	[SerializeField]
	private CharacterVoiceTransformProvider m_transformProvider;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("This value can be pretty high because the lowpass filter is also attenuating")]
	private float muffleAttenuation = 0.85f;

	private AudioSource m_source;

	private string m_parameter;

	private MicrophoneSetting microphoneSetting;

	private PushToTalkSetting pushToTalkSetting;

	private string m_setMicrophoneDevice;

	private Recorder m_Recorder;

	private bool m_currentlyTransmitting;

	private float audioLevel = 0.5f;

	private bool firstTime = true;

	private float _lastMeasuredFalloff = 1f;

	private CharacterData m_characterData;

	private bool m_allowedToCommunicate;

	[SerializeField]
	private PhotonView m_photonView;

	public const float DEFAULT_VOICE_VOLUME = 0.5f;

	public bool transmitting;

	internal AudioSource audioSource { get; private set; }

	public float[] LastAudioBuffer { get; private set; }

	public float LastReadSquaredMax { get; private set; }

	public bool IsMuffled
	{
		get
		{
			if (m_character.data.dead || !AfflictionWouldMuffle(m_character.refs.afflictions))
			{
				if (Object.op_Implicit((Object)(object)Character.localCharacter) && !Character.localCharacter.data.dead)
				{
					return AfflictionWouldMuffle(Character.localCharacter.refs.afflictions);
				}
				return false;
			}
			return true;
		}
	}

	public bool IsStolen => m_transformProvider.HasOverride;

	public bool Initialized { get; private set; }

	private bool AfflictionWouldMuffle(CharacterAfflictions afflictions)
	{
		return afflictions?.isStruggling ?? false;
	}

	private void OnEnable()
	{
		GlobalEvents.OnCharacterAudioLevelsUpdated = (Action)Delegate.Combine(GlobalEvents.OnCharacterAudioLevelsUpdated, new Action(UpdateAudioLevel));
	}

	private void OnDisable()
	{
		GlobalEvents.OnCharacterAudioLevelsUpdated = (Action)Delegate.Remove(GlobalEvents.OnCharacterAudioLevelsUpdated, new Action(UpdateAudioLevel));
	}

	private void Awake()
	{
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(CheckCommunicationWithCharacter));
	}

	private void UpdateAudioLevel()
	{
		if (AudioLevels.PlayerAudioLevels.ContainsKey(((MonoBehaviourPun)m_character).photonView.Owner.UserId))
		{
			float num = AudioLevels.PlayerAudioLevels[((MonoBehaviourPun)m_character).photonView.Owner.UserId];
			audioLevel = num;
		}
		else
		{
			audioLevel = 0.5f;
		}
	}

	private void Start()
	{
		m_Recorder = ((Component)this).GetComponent<Recorder>();
		m_character = ((Component)this).GetComponentInParent<Character>();
		microphoneSetting = GameHandler.Instance.SettingsHandler.GetSetting<MicrophoneSetting>();
		pushToTalkSetting = GameHandler.Instance.SettingsHandler.GetSetting<PushToTalkSetting>();
		audioSource = ((Component)this).GetComponent<AudioSource>();
		m_character.TryGetGlobalPlayerData(out m_characterData);
		voiceObscuranceFilter = ((Component)this).GetComponent<VoiceObscuranceFilter>();
		_audioListener = ((Component)MainCamera.instance).GetComponent<AudioListener>();
		m_source = ((Component)this).GetComponent<AudioSource>();
		if (m_character.refs.view.IsMine)
		{
			PlatformManager.Platform.CanCommunicate((Action<RestrictedReason>)((RestrictedReason allowed) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Invalid comparison between Unknown and I4
				m_allowedToCommunicate = (int)allowed == 0;
				CheckCommunicationPrivilegesOnAllPlayers();
				Initialized = true;
			}));
		}
		else
		{
			m_allowedToCommunicate = true;
			Initialized = true;
		}
		OnPlayerJoined(m_character);
		if (!m_character.IsLocal)
		{
			byte b = PlayerHandler.AssignMixerGroup(m_character);
			if (b != byte.MaxValue)
			{
				m_source.outputAudioMixerGroup = GetMixerGroup(b);
				m_parameter = GetMixerGroupParameter(b);
			}
			m_mixer.SetFloat("VoicePitch", (RunSettings.GetValue(RunSettings.SETTINGTYPE.TimeScale) == 1) ? 1.5f : 1f);
			UpdateAudioLevel();
		}
	}

	private void OnDestroy()
	{
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(CheckCommunicationWithCharacter));
	}

	private void DoCommunicationCheck()
	{
		if (m_character.refs.view.IsMine)
		{
			PlatformManager.Platform.CanCommunicate((Action<RestrictedReason>)((RestrictedReason allowed) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Invalid comparison between Unknown and I4
				m_allowedToCommunicate = (int)allowed == 0;
			}));
		}
		else
		{
			CheckCommunicationWithCharacter(m_character);
		}
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		if (m_character != null)
		{
			LastReadSquaredMax = ((_lastMeasuredFalloff < 0.01f) ? 0f : (Mathf.Max(data) / _lastMeasuredFalloff));
			LastReadSquaredMax *= LastReadSquaredMax;
			LastAudioBuffer = data;
		}
	}

	private AudioMixerGroup GetMixerGroup(byte group)
	{
		return group switch
		{
			0 => m_mixerGroup1, 
			1 => m_mixerGroup2, 
			2 => m_mixerGroup3, 
			3 => m_mixerGroup4, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private string GetMixerGroupParameter(byte group)
	{
		return "Voice" + (group + 1) + "Effects";
	}

	private void Update()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Object.op_Implicit((Object)(object)Singleton<PeakHandler>.Instance) && Singleton<PeakHandler>.Instance.isPlayingCinematic;
		m_source.spatialBlend = ((!flag) ? 1 : 0);
		m_source.bypassReverbZones = flag;
		if (flag)
		{
			m_source.volume = audioLevel;
			_lastMeasuredFalloff = 1f;
		}
		else
		{
			Vector3 val = (m_character.IsLocal ? m_character.GetBodypart(BodypartType.Head).transform.position : ((Component)this).transform.position);
			float num = Mathf.InverseLerp(10f, 1000f, Vector3.Distance(val, ((Component)_audioListener).transform.position));
			_lastMeasuredFalloff = Mathf.Clamp01(1f - Mathf.Log(Mathf.Lerp(1f, 10f, num)));
			_003F val2 = m_source;
			float volume;
			if (IsMuffled)
			{
				volume = muffleAttenuation * audioLevel;
			}
			else if (m_character.data.fullyConscious || m_character.IsGhost)
			{
				volume = audioLevel;
			}
			else
			{
				volume = ((m_character.data.passedOut && !m_character.data.fullyPassedOut) ? (audioLevel * Mathf.Clamp01(1f - m_character.data.passOutValue)) : 0f);
			}
			((AudioSource)val2).volume = volume;
		}
		PushToTalk();
		if (m_allowedToCommunicate)
		{
			CharacterData characterData = m_characterData;
			if (characterData == null || !characterData.isBlocked)
			{
				goto IL_01a5;
			}
		}
		m_Recorder.TransmitEnabled = false;
		m_currentlyTransmitting = false;
		goto IL_01a5;
		IL_01a5:
		bool mute = (Object)(object)m_characterData == (Object)null || m_characterData.isMuted || m_characterData.isBlocked;
		audioSource.mute = mute;
		if (m_character.IsLocal && !m_character.isBot)
		{
			string id = microphoneSetting.Value.id;
			if (id != m_setMicrophoneDevice && !string.IsNullOrEmpty(id))
			{
				m_setMicrophoneDevice = id;
				m_Recorder.MicrophoneDevice = new DeviceInfo(id, (DeviceFeatures)null);
			}
		}
	}

	private void PushToTalk()
	{
		bool flag = (transmitting = ((EnumSetting<PushToTalkSetting.PushToTalkType>)pushToTalkSetting).Value == PushToTalkSetting.PushToTalkType.VoiceActivation || (m_character.input.pushToTalkPressed && ((EnumSetting<PushToTalkSetting.PushToTalkType>)pushToTalkSetting).Value == PushToTalkSetting.PushToTalkType.PushToTalk) || (!m_character.input.pushToTalkPressed && ((EnumSetting<PushToTalkSetting.PushToTalkType>)pushToTalkSetting).Value == PushToTalkSetting.PushToTalkType.PushToMute));
		if (flag != m_currentlyTransmitting || firstTime)
		{
			firstTime = false;
			m_currentlyTransmitting = flag;
			m_Recorder.TransmitEnabled = flag;
		}
	}

	private void LateUpdate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!m_character.IsLocal)
		{
			((Component)this).transform.position = m_transformProvider.GetVoicePosition(updateTarget: true);
		}
	}

	public void CheckCommunicationWithCharacter(Character c)
	{
		((MonoBehaviour)this).StartCoroutine(AsyncCheckCommunicationWithUser(((MonoBehaviourPun)c).photonView.Controller));
	}

	public IEnumerator AsyncCheckCommunicationWithUser(Player p)
	{
		CharacterData characterData;
		while (!CharacterData.TryGetPlayerData(p, out characterData))
		{
			yield return (object)new WaitForSeconds(1f);
		}
		CheckCommunicationWithUser(p);
	}

	public void CheckCommunicationWithUser(Player p)
	{
		if (CharacterData.TryGetPlayerData(p, out var characterData))
		{
			ulong.TryParse((string)p.CustomProperties[(object)"UserID"], out var _);
			characterData.canCommunicateWith = true;
			characterData.isMuted = false;
		}
	}

	private void CheckCommunicationPrivilegesOnAllPlayers()
	{
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		foreach (Player p in playerListOthers)
		{
			CheckCommunicationWithUser(p);
		}
	}

	private void OnPlayerJoined(Character c)
	{
		if (m_character.refs.view.IsMine)
		{
			if (Initialized)
			{
				CheckCommunicationWithUser(((MonoBehaviourPun)c).photonView.Controller);
			}
			SetUserName(c);
		}
	}

	private void SetUserName(Character CharacterIn)
	{
	}
}
