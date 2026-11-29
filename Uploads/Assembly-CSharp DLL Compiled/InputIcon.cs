using System;
using TMPro;
using UnityEngine;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Settings;

public class InputIcon : MonoBehaviour
{
	private TMP_Text text;

	public GameObject hold;

	public InputSpriteData.InputAction action;

	public TMP_SpriteAsset keyboardSprites;

	public TMP_SpriteAsset xboxSprites;

	public TMP_SpriteAsset switchSprites;

	public TMP_SpriteAsset ps5Sprites;

	public TMP_SpriteAsset ps4Sprites;

	public bool disableIfController;

	public bool disableIfKeyboard;

	private ControllerIconSetting setting;

	private void Awake()
	{
		text = ((Component)this).GetComponent<TMP_Text>();
	}

	private void Start()
	{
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (setting == null)
		{
			if ((Object)(object)GameHandler.Instance == (Object)null)
			{
				return;
			}
			setting = GameHandler.Instance.SettingsHandler.GetSetting<ControllerIconSetting>();
		}
		if ((int)scheme == 0 || ((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.KBM)
		{
			text.spriteAsset = keyboardSprites;
		}
		else if ((int)scheme == 1)
		{
			if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Auto)
			{
				GamepadType gamepadType = InputHandler.GetGamepadType();
				if ((int)gamepadType == 1)
				{
					text.spriteAsset = xboxSprites;
				}
				else if ((int)gamepadType == 2)
				{
					text.spriteAsset = ps5Sprites;
				}
				else if ((int)gamepadType == 3)
				{
					text.spriteAsset = ps5Sprites;
				}
				else if ((int)gamepadType == 4)
				{
					text.spriteAsset = xboxSprites;
				}
				else if ((int)gamepadType == 0)
				{
					text.spriteAsset = SingletonAsset<InputSpriteData>.Instance.xboxSprites;
				}
			}
			else if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Style1)
			{
				text.spriteAsset = xboxSprites;
			}
			else if (((EnumSetting<ControllerIconSetting.IconMode>)setting).Value == ControllerIconSetting.IconMode.Style2)
			{
				text.spriteAsset = ps5Sprites;
			}
		}
		SetText(scheme);
	}

	private void SetText(InputScheme scheme)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		if ((int)scheme == 1)
		{
			((Behaviour)text).enabled = !disableIfController;
		}
		else if ((int)scheme == 0)
		{
			((Behaviour)text).enabled = !disableIfKeyboard;
		}
		string value;
		if ((int)scheme == 1 && action == InputSpriteData.InputAction.Scroll)
		{
			value = SingletonAsset<InputSpriteData>.Instance.GetSpriteTag(InputSpriteData.InputAction.ScrollForward, scheme) + SingletonAsset<InputSpriteData>.Instance.GetSpriteTag(InputSpriteData.InputAction.ScrollBackward, scheme);
		}
		else
		{
			value = (((int)scheme != 1 || action != InputSpriteData.InputAction.PushToTalk) ? SingletonAsset<InputSpriteData>.Instance.GetSpriteTag(action, scheme) : "<sprite=4 tint=1>+<sprite=5 tint=1>");
		}
		if (!string.IsNullOrEmpty(value))
		{
			text.text = value;
		}
		if ((int)scheme == 1 && (Object)(object)hold != (Object)null)
		{
			hold.SetActive(action == InputSpriteData.InputAction.Throw || action == InputSpriteData.InputAction.HoldInteract);
		}
	}
}
