using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using Zorro.Settings;

public class LodQuality : CustomLocalizedEnumSetting<LodQuality.Quality>, IExposedSetting
{
	public enum Quality
	{
		Low,
		Medium,
		High
	}

	public override void ApplyValue()
	{
		QualitySettings.lodBias = GetBias(((EnumSetting<Quality>)this).Value);
	}

	private float GetBias(Quality value)
	{
		return value switch
		{
			Quality.High => 1f, 
			Quality.Medium => 0.85f, 
			_ => 0.7f, 
		};
	}

	protected override Quality GetDefaultValue()
	{
		if (SettingsHandler.IsOnSteamDeck)
		{
			return Quality.Low;
		}
		return Quality.Medium;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "World Quality";
	}

	public string GetCategory()
	{
		return "Graphics";
	}
}
