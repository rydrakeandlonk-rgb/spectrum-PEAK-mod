using System;
using System.Collections.Generic;
using System.Linq;
using Zorro.Settings;

public abstract class CustomLocalizedEnumSetting<T> : EnumSetting<T>, ICustomLocalizedEnumSetting where T : unmanaged, Enum
{
	public virtual List<string> GetCustomLocalizedChoices()
	{
		return (from s in ((EnumSetting<T>)this).GetUnlocalizedChoices()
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
