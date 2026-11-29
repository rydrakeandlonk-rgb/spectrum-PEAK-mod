using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class AOSetting : CustomLocalizedOffOnSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override OffOnMode GetDefaultValue()
	{
		if (!SettingsHandler.IsOnSteamDeck)
		{
			return (OffOnMode)1;
		}
		return (OffOnMode)0;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Ambient Occlusion";
	}

	public string GetCategory()
	{
		return "Graphics";
	}
}
