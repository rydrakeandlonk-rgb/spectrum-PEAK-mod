using UnityEngine.Audio;
using Zorro.Settings;

public class MusicVolumeSetting : VolumeSetting, IExposedSetting
{
	public MusicVolumeSetting(AudioMixerGroup mixerGroup)
		: base(mixerGroup)
	{
	}

	public override string GetParameterName()
	{
		return "MusicVolume";
	}

	public string GetDisplayName()
	{
		return "Music Volume";
	}

	public string GetCategory()
	{
		return "Audio";
	}
}
