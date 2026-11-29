using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class ClimbInputSetting : CustomLocalizedEnumSetting<ClimbInputSetting.InputMode>, IExposedSetting, IConditionalSetting
{
	public enum InputMode
	{
		SettingHold,
		SettingToggle
	}

	public override void ApplyValue()
	{
	}

	protected override InputMode GetDefaultValue()
	{
		return InputMode.SettingHold;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "CLIMBINPUT";
	}

	public string GetCategory()
	{
		return "Controls";
	}

	public bool ShouldShow()
	{
		return true;
	}
}
