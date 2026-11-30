using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using Zorro.Settings;

public class VSyncSetting : CustomLocalizedEnumSetting<VSyncSetting.VSyncMode>, IExposedSetting
{
	public enum VSyncMode
	{
		None,
		Enabled
	}

	public override void ApplyValue()
	{
		QualitySettings.vSyncCount = (int)((EnumSetting<VSyncMode>)this).Value;
	}

	protected override VSyncMode GetDefaultValue()
	{
		return (VSyncMode)QualitySettings.vSyncCount;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Vsync";
	}

	public string GetCategory()
	{
		return "Graphics";
	}

	public override List<string> GetUnlocalizedChoices()
	{
		return new List<string> { "OFF", "ON" };
	}
}
