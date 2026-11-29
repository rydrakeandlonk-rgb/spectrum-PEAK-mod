using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class LanguageSetting : CustomLocalizedEnumSetting<LocalizedText.Language>, IExposedSetting
{
	public override void ApplyValue()
	{
		LocalizedText.SetLanguage((int)((EnumSetting<LocalizedText.Language>)this).Value);
	}

	protected override LocalizedText.Language GetDefaultValue()
	{
		return LocalizedText.GetSystemLanguage();
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Language";
	}

	public override List<string> GetCustomLocalizedChoices()
	{
		List<string> list = new List<string>();
		int num = ((EnumSetting<LocalizedText.Language>)this).Value.GetType().GetEnumNames().Length;
		for (int i = 0; i < num; i++)
		{
			list.Add(LocalizedText.GetText("CURRENT_LANGUAGE", (LocalizedText.Language)i));
		}
		return list;
	}

	public string GetCategory()
	{
		return "General";
	}
}
