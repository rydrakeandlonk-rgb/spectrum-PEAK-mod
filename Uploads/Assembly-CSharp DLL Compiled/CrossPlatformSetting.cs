using System.Collections.Generic;
using Photon.Pun;
using UnityEngine.Localization;
using Zorro.Settings;

public class CrossPlatformSetting : CustomLocalizedOffOnSetting, IExposedSetting, IConditionalSetting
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

	public string GetCategory()
	{
		return "General";
	}

	public string GetDisplayName()
	{
		return "CROSSPLAY";
	}

	public bool ShouldShow()
	{
		return !PhotonNetwork.InRoom;
	}
}
