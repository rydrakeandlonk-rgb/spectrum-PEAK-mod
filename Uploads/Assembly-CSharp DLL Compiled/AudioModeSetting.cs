using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class AudioModeSetting : EnumSetting<AudioModeSetting.AudioMode>, IExposedSetting
{
	public enum AudioMode
	{
		Stereo,
		Mono
	}

	public override void ApplyValue()
	{
	}

	protected override AudioMode GetDefaultValue()
	{
		return AudioMode.Stereo;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Audio Mode";
	}

	public string GetCategory()
	{
		return "Audio";
	}
}
