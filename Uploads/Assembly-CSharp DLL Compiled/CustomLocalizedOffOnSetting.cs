using System;
using System.Collections.Generic;
using System.Linq;
using Zorro.Settings;

public abstract class CustomLocalizedOffOnSetting : OffOnSetting, ICustomLocalizedEnumSetting
{
	public List<string> GetCustomLocalizedChoices()
	{
		return (from s in ((EnumSetting<OffOnMode>)(object)this).GetUnlocalizedChoices()
			select LocalizedText.GetText(s)).ToList();
	}

	public void DeregisterCustomLocalized(Action action)
	{
		LocalizedText.OnLangugageChanged = (Action)Delegate.Remove(LocalizedText.OnLangugageChanged, action);
	}

	public void RegisterCustomLocalized(Action action)
	{
		LocalizedText.OnLangugageChanged = (Action)Delegate.Combine(LocalizedText.OnLangugageChanged, action);
	}
}
