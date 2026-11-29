using System;
using TMPro;
using UnityEngine;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Settings;

[RequireComponent(typeof(TMP_Text))]
public class InLineInputPrompts : MonoBehaviour
{
	private TMP_Text text;

	private LocalizedText loc;

	private string originalText;

	private ControllerIconSetting setting;

	private void Awake()
	{
		text = ((Component)this).GetComponent<TMP_Text>();
		loc = ((Component)this).GetComponent<LocalizedText>();
		originalText = text.text;
		setting = GameHandler.Instance.SettingsHandler.GetSetting<ControllerIconSetting>();
	}

	private void OnEnable()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		InputHandler instance = RetrievableResourceSingleton<InputHandler>.Instance;
		instance.InputSchemeChanged = (Action<InputScheme>)Delegate.Combine(instance.InputSchemeChanged, new Action<InputScheme>(OnDeviceChange));
		OnDeviceChange(InputHandler.GetCurrentUsedInputScheme());
	}

	private void OnDisable()
	{
		InputHandler instance = RetrievableResourceSingleton<InputHandler>.Instance;
		instance.InputSchemeChanged = (Action<InputScheme>)Delegate.Remove(instance.InputSchemeChanged, new Action<InputScheme>(OnDeviceChange));
	}

	private void OnDeviceChange(InputScheme scheme)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UpdateText(scheme);
		UpdateSprites(scheme);
	}

	private void UpdateText(InputScheme scheme)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		string text = originalText;
		if (Object.op_Implicit((Object)(object)loc))
		{
			text = loc.GetText();
			((Behaviour)loc).enabled = false;
		}
		if (text.Contains("[") && text.Contains("]"))
		{
			foreach (object value in Enum.GetValues(typeof(InputSpriteData.InputAction)))
			{
				if (text.ToUpperInvariant().Contains(value.ToString().ToUpperInvariant()))
				{
					string spriteTag = SingletonAsset<InputSpriteData>.Instance.GetSpriteTag((InputSpriteData.InputAction)value, scheme);
					if (!string.IsNullOrEmpty(spriteTag))
					{
						string oldValue = $"[{value}]".ToUpperInvariant();
						text = text.Replace(oldValue, spriteTag);
					}
				}
			}
		}
		this.text.text = text;
	}

	private void UpdateSprites(InputScheme scheme)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if ((int)scheme == 0 || ((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.KBM)
		{
			text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.keyboardSprites;
		}
		else
		{
			if ((int)scheme != 1)
			{
				return;
			}
			if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Auto)
			{
				GamepadType gamepadType = InputHandler.GetGamepadType();
				if ((int)gamepadType == 1)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.xboxSprites;
				}
				else if ((int)gamepadType == 2)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.ps5Sprites;
				}
				else if ((int)gamepadType == 3)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.ps5Sprites;
				}
				else if ((int)gamepadType == 4)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.xboxSprites;
				}
				else if ((int)gamepadType == 5)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.switchSprites;
				}
				else if ((int)gamepadType == 0)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.xboxSprites;
				}
			}
			else if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Style1)
			{
				text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.xboxSprites;
			}
			else if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Style2)
			{
				text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.ps5Sprites;
			}
		}
	}
}
