using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Device;
using Zorro.Core;
using Zorro.Settings;
using Zorro.Settings.DebugUI;

public class FullscreenEnumSetting : Setting, IEnumSetting, IExposedSetting, ICustomLocalizedEnumSetting
{
	public override void ApplyValue()
	{
	}

	public override SettingUI GetDebugUI(ISettingHandler settingHandler)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		return (SettingUI)new EnumSettingsUI((IEnumSetting)(object)this, settingHandler);
	}

	public override GameObject GetSettingUICell()
	{
		return SingletonAsset<InputCellMapper>.Instance.EnumSettingCell;
	}

	public override void Load(ISettingsSaveLoad loader)
	{
	}

	public override void Save(ISettingsSaveLoad saver)
	{
	}

	public string GetDisplayName()
	{
		return "Window Mode";
	}

	public string GetCategory()
	{
		return "Graphics";
	}

	public List<string> GetUnlocalizedChoices()
	{
		return new List<string> { "Windowed", "Fullscreen", "Windowed Fullscreen" };
	}

	public int GetValue()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		return (int)fullScreenMode switch
		{
			3 => 0, 
			0 => 1, 
			1 => 2, 
			_ => 0, 
		};
	}

	public void SetValue(int v, ISettingHandler settingHandler, bool fromUI)
	{
		switch (v)
		{
		case 0:
			Screen.fullScreenMode = (FullScreenMode)3;
			break;
		case 1:
			Screen.fullScreenMode = (FullScreenMode)0;
			break;
		case 2:
			Screen.fullScreenMode = (FullScreenMode)1;
			break;
		}
	}

	public List<string> GetCustomLocalizedChoices()
	{
		return (from s in GetUnlocalizedChoices()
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
