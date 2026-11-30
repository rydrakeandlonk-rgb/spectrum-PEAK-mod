using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using Unity.Multiplayer.PlayMode;
using UnityEngine.Audio;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Settings;

public class SettingsHandler : ISettingHandler
{
	private List<Setting> settings;

	private ISettingsSaveLoad _settingsSaveLoad;

	public static SettingsHandler Instance;

	public static AudioMixer OriginalMixer;

	public static bool IsOnSteamDeck
	{
		get
		{
			if (!CurrentPlayer.Tags.Contains("NoSteam"))
			{
				return SteamUtils.IsSteamRunningOnSteamDeck();
			}
			return false;
		}
	}

	public SettingsHandler()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		settings = new List<Setting>(30);
		_settingsSaveLoad = (ISettingsSaveLoad)(object)new CustomSettingsSaveLoad();
		AddSetting((Setting)(object)new LanguageSetting());
		AddSetting((Setting)(object)new FovSetting());
		AddSetting((Setting)(object)new ExtraFovSetting());
		AddSetting((Setting)(object)new FullscreenEnumSetting());
		AddSetting((Setting)new ResolutionSetting());
		AddSetting((Setting)(object)new FPSCapSetting());
		AddSetting((Setting)(object)new VSyncSetting());
		AddSetting((Setting)(object)new MicrophoneSetting());
		AddSetting((Setting)(object)new RenderScaleSetting());
		AddSetting((Setting)(object)new ShadowDistanceSettings());
		AddSetting((Setting)(object)new TextureQualitySetting());
		AddSetting((Setting)(object)new PushToTalkSetting());
		AddSetting((Setting)(object)new MasterVolumeSetting(SingletonAsset<StaticReferences>.Instance.masterMixerGroup));
		AddSetting((Setting)(object)new SFXVolumeSetting(SingletonAsset<StaticReferences>.Instance.masterMixerGroup));
		AddSetting((Setting)(object)new MusicVolumeSetting(SingletonAsset<StaticReferences>.Instance.masterMixerGroup));
		AddSetting((Setting)(object)new VoiceVolumeSetting(SingletonAsset<StaticReferences>.Instance.masterMixerGroup));
		OriginalMixer = SingletonAsset<StaticReferences>.Instance.masterMixerGroup.audioMixer;
		AddSetting((Setting)(object)new MouseSensitivitySetting());
		AddSetting((Setting)(object)new ControllerSensitivitySetting());
		AddSetting((Setting)(object)new LodQuality());
		AddSetting((Setting)(object)new AOSetting());
		AddSetting((Setting)(object)new ControllerIconSetting());
		AddSetting((Setting)(object)new InvertXSetting());
		AddSetting((Setting)(object)new InvertYSetting());
		AddSetting((Setting)(object)new JumpToClimbSetting());
		AddSetting((Setting)(object)new ClimbInputSetting());
		AddSetting((Setting)(object)new SprintInputSetting());
		AddSetting((Setting)(object)new CrossPlatformSetting());
		AddSetting((Setting)(object)new LobbyTypeSetting());
		AddSetting((Setting)(object)new HideRoomCodeSetting());
		AddSetting((Setting)(object)new HeadBobSetting());
		AddSetting((Setting)(object)new CannibalismSetting());
		AddSetting((Setting)(object)new BugPhobiaSetting());
		AddSetting((Setting)(object)new ZombiePhobiaSetting());
		AddSetting((Setting)(object)new PhotosensitiveSetting());
		AddSetting((Setting)(object)new ColorblindSetting());
		AddSetting((Setting)(object)new LookerSetting());
		DebugUIHandler instance = Singleton<DebugUIHandler>.Instance;
		if (instance != null)
		{
			instance.RegisterPage("Settings", (Func<DebugPage>)(() =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000d: Expected Obj, but got Unknown
				return (DebugPage)new SettingsPage(settings, (ISettingHandler)(object)this);
			}));
		}
		Instance = this;
	}

	public void AddSetting(Setting setting)
	{
		settings.Add(setting);
		setting.Load(_settingsSaveLoad);
		setting.ApplyValue();
	}

	public void SaveSetting(Setting setting)
	{
		setting.Save(_settingsSaveLoad);
		_settingsSaveLoad.WriteToDisk();
	}

	public T GetSetting<T>() where T : Setting
	{
		foreach (Setting setting in settings)
		{
			T val = (T)(object)((setting is T) ? setting : null);
			if (val != null)
			{
				return val;
			}
		}
		return default;
	}

	public IEnumerable<Setting> GetAllSettings()
	{
		return settings;
	}

	public void Update()
	{
		foreach (Setting setting in settings)
		{
			setting.Update();
		}
	}
}
