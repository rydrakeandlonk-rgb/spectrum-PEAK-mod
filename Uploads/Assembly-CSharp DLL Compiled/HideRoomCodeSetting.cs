using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class HideRoomCodeSetting : CustomLocalizedOffOnSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override OffOnMode GetDefaultValue()
	{
		return (OffOnMode)1;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "HIDEROOMCODE";
	}

	public string GetCategory()
	{
		return "General";
	}
}
