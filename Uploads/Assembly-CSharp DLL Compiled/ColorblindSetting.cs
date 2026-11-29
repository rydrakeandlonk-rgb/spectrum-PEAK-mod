using System.Collections.Generic;
using Photon.Pun;
using UnityEngine.Localization;
using Zorro.Settings;

public class ColorblindSetting : CustomLocalizedOffOnSetting, IExposedSetting, IConditionalSetting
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
		return "COLORBLINDNESSMODE";
	}

	public string GetCategory()
	{
		return "Accessibility";
	}

	public bool ShouldShow()
	{
		return !PhotonNetwork.InRoom;
	}
}
