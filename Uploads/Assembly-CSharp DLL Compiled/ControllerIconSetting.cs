using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class ControllerIconSetting : CustomLocalizedEnumSetting<ControllerIconSetting.IconMode>, IExposedSetting, IConditionalSetting
{
	public enum IconMode
	{
		Auto,
		Style1,
		Style2,
		KBM
	}

	public override void ApplyValue()
	{
	}

	protected override IconMode GetDefaultValue()
	{
		return IconMode.Auto;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "INPUTICONS";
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
