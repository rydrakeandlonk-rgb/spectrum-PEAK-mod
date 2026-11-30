using UnityEngine.Audio;
using Zorro.Settings;

public class SFXVolumeSetting : VolumeSetting, IExposedSetting
{
	public SFXVolumeSetting(AudioMixerGroup mixerGroup)
		: base(mixerGroup)
	{
	}

	public override string GetParameterName()
	{
		return "SFXVolume";
	}

	public string GetDisplayName()
	{
		return "SFX Volume";
	}

	public string GetCategory()
	{
		return "Audio";
	}
}
