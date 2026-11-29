using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Localization;
using Zorro.Settings;

public class LobbyTypeSetting : CustomLocalizedEnumSetting<LobbyTypeSetting.LobbyType>, IExposedSetting, IConditionalSetting
{
	public enum LobbyType
	{
		Friends,
		InviteOnly
	}

	public override void ApplyValue()
	{
	}

	public override void Load(ISettingsSaveLoad loader)
	{
		((EnumSetting<LobbyType>)this).Load(loader);
		if (!PlayerPrefs.HasKey("DEFAULT_CHANGE_LOBBY_TYPE"))
		{
			((EnumSetting<LobbyType>)this).Value = ((EnumSetting<LobbyType>)this).GetDefaultValue();
		}
	}

	public override void Save(ISettingsSaveLoad saver)
	{
		((EnumSetting<LobbyType>)this).Save(saver);
		PlayerPrefs.SetInt("DEFAULT_CHANGE_LOBBY_TYPE", 1);
	}

	protected override LobbyType GetDefaultValue()
	{
		return LobbyType.InviteOnly;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public override List<string> GetUnlocalizedChoices()
	{
		return new List<string> { "Friends", "Invite Only" };
	}

	public string GetDisplayName()
	{
		return "Lobby Mode";
	}

	public string GetCategory()
	{
		return "General";
	}

	public bool ShouldShow()
	{
		return !PhotonNetwork.InRoom;
	}
}
