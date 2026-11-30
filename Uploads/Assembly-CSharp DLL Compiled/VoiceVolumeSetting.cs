using UnityEngine.Audio;
using Zorro.Settings;

public class VoiceVolumeSetting : VolumeSetting, IExposedSetting
{
	public VoiceVolumeSetting(AudioMixerGroup mixerGroup)
		: base(mixerGroup)
	{
	}

	public override string GetParameterName()
	{
		return "VoiceVolume";
	}

	public string GetDisplayName()
	{
		return "Voices Volume";
	}

	public string GetCategory()
	{
		return "Audio";
	}
}
