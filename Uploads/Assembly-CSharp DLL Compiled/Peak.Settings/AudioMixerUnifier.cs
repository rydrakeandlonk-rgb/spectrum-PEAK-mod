using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using Zorro.Core;

namespace Peak.Settings;

public class AudioMixerUnifier : MonoBehaviour
{
	private static readonly string[] s_MixerParams = new string[11]
	{
		"EffectsStrength", "LoadingFade", "MasterVolume", "MusicVolume", "SFXVolume", "Voice1Effects", "Voice2Effects", "Voice3Effects", "Voice4Effects", "VoicePitch",
		"VoiceVolume"
	};

	private bool _isInitialized;

	private AudioMixer[] _mixers;

	private AudioMixer _originalMixer;

	private bool ReadyToInitialize
	{
		get
		{
			if (!_isInitialized && Object.op_Implicit((Object)(object)GameHandler.Instance) && GameHandler.Instance.SettingsHandler != null)
			{
				return Object.op_Implicit((Object)(object)SettingsHandler.OriginalMixer);
			}
			return false;
		}
	}

	private void Start()
	{
		if (!ReadyToInitialize)
		{
			Debug.LogWarning((object)"SettingsHandler wasn't initialized when we started! That's probably bad... will attempt to wait");
		}
		else
		{
			InitializeMixers();
		}
	}

	private void Update()
	{
		if (ReadyToInitialize)
		{
			InitializeMixers();
		}
		if (!_isInitialized)
		{
			return;
		}
		AudioMixer[] mixers = _mixers;
		float num = default;
		foreach (AudioMixer val in mixers)
		{
			if ((Object)(object)val == (Object)(object)_originalMixer)
			{
				continue;
			}
			string[] array = s_MixerParams;
			foreach (string text in array)
			{
				if (_originalMixer.GetFloat(text, ref num))
				{
					val.SetFloat(text, num);
					continue;
				}
				Debug.LogError((object)("Ahhh! Original mixer did not have " + text + " param. Something is broken!"));
				((Behaviour)this).enabled = false;
				break;
			}
		}
	}

	private void InitializeMixers()
	{
		_isInitialized = true;
		_mixers = Resources.FindObjectsOfTypeAll<AudioMixer>();
		if (_mixers.Length > 1)
		{
			Debug.LogWarning((object)($"Found {_mixers.Length} in Scene! " + "They are " + string.Join(',', _mixers.Select((AudioMixer mixer) => ((Object)mixer).GetInstanceID())) + ". \n" + $"The static ref'd mixer is {((Object)SingletonAsset<StaticReferences>.Instance.masterMixerGroup.audioMixer).GetInstanceID()}"));
			if ((Object)(object)SingletonAsset<StaticReferences>.Instance.masterMixerGroup.audioMixer != (Object)(object)SettingsHandler.OriginalMixer)
			{
				Debug.LogWarning((object)($"Uh oh! SettingsHandler is looking at mixer {((Object)SettingsHandler.OriginalMixer).GetInstanceID()} " + $"but the one in StaticReferences is {((Object)SingletonAsset<StaticReferences>.Instance.masterMixerGroup.audioMixer).GetInstanceID()}." + " We thought those were always going to be the same one!! Attempting to sync everything to SettingsHandler anyway"));
			}
			_originalMixer = SettingsHandler.OriginalMixer;
		}
		else if (_mixers.Length == 0)
		{
			Debug.LogError((object)"NO MIXERS FOUND AHHHHH!! HOW CAN THIS BE??");
			((Behaviour)this).enabled = false;
		}
		else if ((Object)(object)_mixers[0] != (Object)(object)SettingsHandler.OriginalMixer)
		{
			Debug.LogError((object)($"Uhhh.... we only found one mixer ({((Object)_mixers[0]).GetInstanceID()}) but SettingsHandler is pointing at" + $"{((Object)SettingsHandler.OriginalMixer).GetInstanceID()} which we did NOT find... something is very wrong."));
			_originalMixer = SettingsHandler.OriginalMixer;
		}
		else
		{
			Debug.Log((object)"Single mixer found... we'll just set that to original and do nothing");
			_originalMixer = _mixers[0];
			((Behaviour)this).enabled = false;
		}
	}
}
