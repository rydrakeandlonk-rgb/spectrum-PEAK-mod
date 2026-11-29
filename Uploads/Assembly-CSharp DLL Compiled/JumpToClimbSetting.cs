using System.Collections.Generic;
using UnityEngine.Localization;
using Zorro.Settings;

public class JumpToClimbSetting : CustomLocalizedOffOnSetting, IExposedSetting, IConditionalSetting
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
		return "JUMPTOCLIMB";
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
