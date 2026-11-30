using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zorro.Core;
using Zorro.Settings;
using Zorro.Settings.DebugUI;

public class MicrophoneSetting : Setting, IEnumSetting, IExposedSetting, IConditionalSetting
{
	public struct MicrophoneInfo
	{
		public string id;

		public string name;

		public override string ToString()
		{
			return id + " (" + name + ")";
		}
	}

	public MicrophoneInfo Value;

	public List<MicrophoneInfo> GetChoices()
	{
		string[] devices = Microphone.devices;
		List<MicrophoneInfo> list = new List<MicrophoneInfo>();
		string[] array = devices;
		foreach (string text in array)
		{
			list.Add(new MicrophoneInfo
			{
				id = text,
				name = text
			});
		}
		return list;
	}

	public override void Load(ISettingsSaveLoad loader)
	{
		string value = default;
		if (loader.TryLoadString(((object)this).GetType(), ref value))
		{
			List<MicrophoneInfo> choices = GetChoices();
			Value = choices.Find((MicrophoneInfo x) => x.id == value);
			if (string.IsNullOrEmpty(Value.id))
			{
				Value = GetDefaultValue();
			}
		}
		else
		{
			Value = GetDefaultValue();
		}
	}

	private MicrophoneInfo GetDefaultValue()
	{
		if (GetChoices().Count == 0)
		{
			return default;
		}
		return GetChoices().First();
	}

	public override void Save(ISettingsSaveLoad saver)
	{
		saver.SaveString(((object)this).GetType(), Value.id);
	}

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

	public List<string> GetUnlocalizedChoices()
	{
		return (from info in GetChoices()
			select info.name).ToList();
	}

	public int GetValue()
	{
		return (from info in GetChoices()
			select info.id).ToList().IndexOf(Value.id);
	}

	public void SetValue(int v, ISettingHandler settingHandler, bool fromUI)
	{
		MicrophoneInfo value = GetChoices()[v];
		Value = value;
		((Setting)this).ApplyValue();
		settingHandler.SaveSetting((Setting)(object)this);
	}

	public string GetDisplayName()
	{
		return "Microphone";
	}

	public string GetCategory()
	{
		return "Audio";
	}

	public bool ShouldShow()
	{
		return true;
	}
}
