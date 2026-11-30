using UnityEngine.Audio;
using Zorro.Settings;

public class MasterVolumeSetting : VolumeSetting, IExposedSetting
{
	public MasterVolumeSetting(AudioMixerGroup mixerGroup)
		: base(mixerGroup)
	{
	}

	public override string GetParameterName()
	{
		return "MasterVolume";
	}

	public string GetDisplayName()
	{
		return "Master Volume";
	}

	public string GetCategory()
	{
		return "Audio";
	}
}
