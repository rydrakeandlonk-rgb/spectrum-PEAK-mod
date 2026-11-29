using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class InvertXSetting : CustomLocalizedOffOnSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override OffOnMode GetDefaultValue()
	{
		return (OffOnMode)0;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Invert X";
	}

	public string GetCategory()
	{
		return "Controls";
	}
}
