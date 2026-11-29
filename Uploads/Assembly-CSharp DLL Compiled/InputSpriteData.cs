using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Zorro.ControllerSupport;
using Zorro.Core;

[CreateAssetMenu(fileName = "InputSpriteData", menuName = "Scouts/Input Sprite Data")]
public class InputSpriteData : SingletonAsset<InputSpriteData>
{
	public enum InputAction
	{
		Interact,
		HoldInteract,
		UsePrimary,
		UseSecondary,
		Scroll,
		Throw,
		Drop,
		Slot1,
		Slot2,
		Slot3,
		Slot4,
		SpectateLeft,
		SpectateRight,
		Move,
		Aim,
		Sprint,
		Jump,
		Crouch,
		Ping,
		SlotLeft,
		SlotRight,
		DeselectSlot,
		Emote,
		PushToTalk,
		TabLeft,
		TabRight,
		MoveForward,
		MoveBackward,
		MoveLeft,
		MoveRight,
		ScrollForward,
		ScrollBackward,
		Pause
	}

	public TMP_SpriteAsset keyboardSprites;

	public TMP_SpriteAsset xboxSprites;

	public TMP_SpriteAsset switchSprites;

	public TMP_SpriteAsset ps5Sprites;

	public TMP_SpriteAsset ps4Sprites;

	public static Dictionary<InputAction, string> ActionToHardcodedSpriteKeyboard = new Dictionary<InputAction, string>
	{
		{
			InputAction.Aim,
			"<sprite=108 tint=1>"
		},
		{
			InputAction.Move,
			"<sprite=115 tint=1>"
		},
		{
			InputAction.Scroll,
			"<sprite=112 tint=1>"
		}
	};

	public static Dictionary<InputAction, string> ActionToBackendNameKeyboard = new Dictionary<InputAction, string>
	{
		{
			InputAction.Interact,
			"Interact"
		},
		{
			InputAction.HoldInteract,
			"Interact"
		},
		{
			InputAction.UsePrimary,
			"UsePrimary"
		},
		{
			InputAction.UseSecondary,
			"UseSecondary"
		},
		{
			InputAction.Scroll,
			"Scroll"
		},
		{
			InputAction.Throw,
			"Drop"
		},
		{
			InputAction.Drop,
			"Drop"
		},
		{
			InputAction.Slot1,
			"Hotbar1"
		},
		{
			InputAction.Slot2,
			"Hotbar2"
		},
		{
			InputAction.Slot3,
			"Hotbar3"
		},
		{
			InputAction.Slot4,
			"Hotbar4"
		},
		{
			InputAction.SpectateLeft,
			"Hotbar1"
		},
		{
			InputAction.SpectateRight,
			"Hotbar2"
		},
		{
			InputAction.Move,
			"Move"
		},
		{
			InputAction.Aim,
			"Aim"
		},
		{
			InputAction.Sprint,
			"Sprint"
		},
		{
			InputAction.Jump,
			"Jump"
		},
		{
			InputAction.Crouch,
			"Crouch"
		},
		{
			InputAction.Ping,
			"Ping"
		},
		{
			InputAction.SlotLeft,
			"SelectSlotBackward"
		},
		{
			InputAction.SlotRight,
			"SelectSlotForward"
		},
		{
			InputAction.DeselectSlot,
			"UnselectSlot"
		},
		{
			InputAction.Emote,
			"Emote"
		},
		{
			InputAction.PushToTalk,
			"PushToTalk"
		},
		{
			InputAction.TabLeft,
			"TabLeft"
		},
		{
			InputAction.TabRight,
			"TabRight"
		},
		{
			InputAction.MoveForward,
			"MoveForward"
		},
		{
			InputAction.MoveBackward,
			"MoveBackward"
		},
		{
			InputAction.MoveLeft,
			"MoveLeft"
		},
		{
			InputAction.MoveRight,
			"MoveRight"
		},
		{
			InputAction.ScrollForward,
			"ScrollForward"
		},
		{
			InputAction.ScrollBackward,
			"ScrollBackward"
		},
		{
			InputAction.Pause,
			"Pause"
		}
	};

	public static Dictionary<InputAction, string> ActionToBackendNameGamepad = new Dictionary<InputAction, string>
	{
		{
			InputAction.Interact,
			"Interact"
		},
		{
			InputAction.HoldInteract,
			"Interact"
		},
		{
			InputAction.UsePrimary,
			"UsePrimary"
		},
		{
			InputAction.UseSecondary,
			"UseSecondary"
		},
		{
			InputAction.Scroll,
			"Scroll"
		},
		{
			InputAction.Throw,
			"Drop"
		},
		{
			InputAction.Drop,
			"Drop"
		},
		{
			InputAction.Slot1,
			"Hotbar1"
		},
		{
			InputAction.Slot2,
			"Hotbar2"
		},
		{
			InputAction.Slot3,
			"Hotbar3"
		},
		{
			InputAction.Slot4,
			"Hotbar4"
		},
		{
			InputAction.SpectateLeft,
			"SelectSlotBackward"
		},
		{
			InputAction.SpectateRight,
			"SelectSlotForward"
		},
		{
			InputAction.Move,
			"Move"
		},
		{
			InputAction.Aim,
			"Aim"
		},
		{
			InputAction.Sprint,
			"SprintToggle"
		},
		{
			InputAction.Jump,
			"Jump"
		},
		{
			InputAction.Crouch,
			"CrouchToggle"
		},
		{
			InputAction.Ping,
			"Ping"
		},
		{
			InputAction.SlotLeft,
			"SelectSlotBackward"
		},
		{
			InputAction.SlotRight,
			"SelectSlotForward"
		},
		{
			InputAction.DeselectSlot,
			"UnselectSlot"
		},
		{
			InputAction.Emote,
			"Emote"
		},
		{
			InputAction.PushToTalk,
			"PushToTalk"
		},
		{
			InputAction.TabLeft,
			"TabLeft"
		},
		{
			InputAction.TabRight,
			"TabRight"
		},
		{
			InputAction.MoveForward,
			"MoveForward"
		},
		{
			InputAction.MoveBackward,
			"MoveBackward"
		},
		{
			InputAction.MoveLeft,
			"MoveLeft"
		},
		{
			InputAction.MoveRight,
			"MoveRight"
		},
		{
			InputAction.ScrollForward,
			"ScrollForward"
		},
		{
			InputAction.ScrollBackward,
			"ScrollBackward"
		},
		{
			InputAction.Pause,
			"Pause"
		}
	};

	private Dictionary<string, string> inputPathToSpriteTagGamepad = new Dictionary<string, string>
	{
		{ "leftShoulder", "<sprite=4 tint=1>" },
		{ "rightShoulder", "<sprite=5 tint=1>" },
		{ "leftTrigger", "<sprite=6 tint=1>" },
		{ "rightTrigger", "<sprite=7 tint=1>" },
		{ "buttonNorth", "<sprite=3 tint=1>" },
		{ "buttonSouth", "<sprite=0 tint=1>" },
		{ "buttonWest", "<sprite=2 tint=1>" },
		{ "buttonEast", "<sprite=1 tint=1>" },
		{ "up", "<sprite=12 tint=1>" },
		{ "down", "<sprite=13 tint=1>" },
		{ "left", "<sprite=14 tint=1>" },
		{ "right", "<sprite=15 tint=1>" },
		{ "start", "<sprite=8 tint=1>" },
		{ "select", "<sprite=9 tint=1>" },
		{ "leftStickPress", "<sprite=10 tint=1>" },
		{ "rightStickPress", "<sprite=11 tint=1>" }
	};

	private Dictionary<string, string> inputPathToSpriteTagKeyboard = new Dictionary<string, string>
	{
		{ "0", "<sprite=0 tint=1>" },
		{ "1", "<sprite=1 tint=1>" },
		{ "2", "<sprite=2 tint=1>" },
		{ "3", "<sprite=3 tint=1>" },
		{ "4", "<sprite=4 tint=1>" },
		{ "5", "<sprite=5 tint=1>" },
		{ "6", "<sprite=6 tint=1>" },
		{ "7", "<sprite=7 tint=1>" },
		{ "8", "<sprite=8 tint=1>" },
		{ "9", "<sprite=9 tint=1>" },
		{ "a", "<sprite=10 tint=1>" },
		{ "b", "<sprite=11 tint=1>" },
		{ "c", "<sprite=12 tint=1>" },
		{ "d", "<sprite=13 tint=1>" },
		{ "e", "<sprite=14 tint=1>" },
		{ "f", "<sprite=15 tint=1>" },
		{ "g", "<sprite=16 tint=1>" },
		{ "h", "<sprite=17 tint=1>" },
		{ "i", "<sprite=18 tint=1>" },
		{ "j", "<sprite=19 tint=1>" },
		{ "k", "<sprite=20 tint=1>" },
		{ "l", "<sprite=21 tint=1>" },
		{ "m", "<sprite=22 tint=1>" },
		{ "n", "<sprite=23 tint=1>" },
		{ "o", "<sprite=24 tint=1>" },
		{ "p", "<sprite=25 tint=1>" },
		{ "q", "<sprite=26 tint=1>" },
		{ "r", "<sprite=27 tint=1>" },
		{ "s", "<sprite=28 tint=1>" },
		{ "t", "<sprite=29 tint=1>" },
		{ "u", "<sprite=30 tint=1>" },
		{ "v", "<sprite=31 tint=1>" },
		{ "w", "<sprite=32 tint=1>" },
		{ "x", "<sprite=33 tint=1>" },
		{ "y", "<sprite=34 tint=1>" },
		{ "z", "<sprite=35 tint=1>" },
		{ "f1", "<sprite=36 tint=1>" },
		{ "f2", "<sprite=37 tint=1>" },
		{ "f3", "<sprite=38 tint=1>" },
		{ "f4", "<sprite=39 tint=1>" },
		{ "f5", "<sprite=40 tint=1>" },
		{ "f6", "<sprite=41 tint=1>" },
		{ "f7", "<sprite=42 tint=1>" },
		{ "f8", "<sprite=43 tint=1>" },
		{ "f9", "<sprite=44 tint=1>" },
		{ "f10", "<sprite=45 tint=1>" },
		{ "f11", "<sprite=46 tint=1>" },
		{ "f12", "<sprite=47 tint=1>" },
		{ "minus", "<sprite=78 tint=1>" },
		{ "equals", "<sprite=80 tint=1>" },
		{ "leftBracket", "<sprite=82 tint=1>" },
		{ "rightBracket", "<sprite=83 tint=1>" },
		{ "backquote", "<sprite=81 tint=1>" },
		{ "tab", "<sprite=53 tint=1>" },
		{ "leftShift", "<sprite=51 tint=1>" },
		{ "rightShift", "<sprite=51 tint=1>" },
		{ "shift", "<sprite=51 tint=1>" },
		{ "leftCtrl", "<sprite=49 tint=1>" },
		{ "rightCtrl", "<sprite=49 tint=1>" },
		{ "ctrl", "<sprite=49 tint=1>" },
		{ "leftAlt", "<sprite=50 tint=1>" },
		{ "rightAlt", "<sprite=50 tint=1>" },
		{ "alt", "<sprite=50 tint=1>" },
		{ "space", "<sprite=69 tint=1>" },
		{ "semicolon", "<sprite=85 tint=1>" },
		{ "quote", "<sprite=100 tint=1>" },
		{ "comma", "<sprite=87 tint=1>" },
		{ "period", "<sprite=88 tint=1>" },
		{ "slash", "<sprite=76 tint=1>" },
		{ "backslash", "<sprite=84 tint=1>" },
		{ "insert", "<sprite=70 tint=1>" },
		{ "delete", "<sprite=71 tint=1>" },
		{ "home", "<sprite=72 tint=1>" },
		{ "end", "<sprite=73 tint=1>" },
		{ "pageUp", "<sprite=74 tint=1>" },
		{ "pageDown", "<sprite=75 tint=1>" },
		{ "upArrow", "<sprite=56 tint=1>" },
		{ "downArrow", "<sprite=58 tint=1>" },
		{ "leftArrow", "<sprite=59 tint=1>" },
		{ "rightArrow", "<sprite=57 tint=1>" },
		{ "numpad0", "<sprite=127 tint=1>" },
		{ "numpad1", "<sprite=128 tint=1>" },
		{ "numpad2", "<sprite=129 tint=1>" },
		{ "numpad3", "<sprite=130 tint=1>" },
		{ "numpad4", "<sprite=131 tint=1>" },
		{ "numpad5", "<sprite=132 tint=1>" },
		{ "numpad6", "<sprite=133 tint=1>" },
		{ "numpad7", "<sprite=134 tint=1>" },
		{ "numpad8", "<sprite=135 tint=1>" },
		{ "numpad9", "<sprite=136 tint=1>" },
		{ "numpadPlus", "<sprite=119 tint=1>" },
		{ "numpadMinus", "<sprite=118 tint=1>" },
		{ "numpadDivide", "<sprite=120 tint=1>" },
		{ "numpadMultiply", "<sprite=121 tint=1>" },
		{ "numpadEnter", "<sprite=122 tint=1>" },
		{ "numpadPeriod", "<sprite=123 tint=1>" },
		{ "capsLock", "<sprite=52 tint=1>" },
		{ "backspace", "<sprite=67 tint=1>" },
		{ "enter", "<sprite=68 tint=1>" },
		{ "esc", "<sprite=54 tint=1>" }
	};

	private Dictionary<string, string> inputPathToSpriteTagMouse = new Dictionary<string, string>
	{
		{ "down", "<sprite=112 tint=1>" },
		{ "up", "<sprite=112 tint=1>" },
		{ "scroll", "<sprite=112 tint=1>" },
		{ "leftButton", "<sprite=109 tint=1>" },
		{ "rightButton", "<sprite=110 tint=1>" },
		{ "middleButton", "<sprite=111 tint=1>" }
	};

	public string GetSpriteTag(InputAction action, InputScheme scheme)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if ((int)scheme == 0)
		{
			if (ActionToHardcodedSpriteKeyboard.ContainsKey(action))
			{
				return ActionToHardcodedSpriteKeyboard[action];
			}
			if (ActionToBackendNameKeyboard.ContainsKey(action))
			{
				string bindingPath = GetBindingPath(ActionToBackendNameKeyboard[action], scheme, out var _);
				return GetSpriteTagFromInputPathKeyboard(bindingPath);
			}
		}
		else if ((int)scheme == 1)
		{
			switch (action)
			{
			case InputAction.Aim:
				return "<sprite=17 tint=1>";
			case InputAction.Move:
				return "<sprite=16 tint=1>";
			}
			if (ActionToBackendNameGamepad.ContainsKey(action))
			{
				string bindingPath2 = GetBindingPath(ActionToBackendNameGamepad[action], scheme, out var _);
				return GetSpriteTagFromInputPathGamepad(bindingPath2);
			}
		}
		return "";
	}

	public static string GetBindingPath(string actionName, InputScheme scheme, out bool hasOverride)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		hasOverride = false;
		InputAction val = InputSystem.actions.FindAction(actionName, false);
		if (val != null)
		{
			Enumerator<InputBinding> enumerator = val.bindings.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					InputBinding current = enumerator.Current;
					if ((int)scheme == 0 && (current.effectivePath.Contains("<Keyboard>") || current.effectivePath.Contains("<Mouse>")))
					{
						hasOverride = !string.IsNullOrEmpty(current.overridePath);
						return current.effectivePath;
					}
					if (((int)scheme == 1 || (int)scheme == 2) && current.effectivePath.Contains("<Gamepad>"))
					{
						hasOverride = !string.IsNullOrEmpty(current.overridePath);
						return current.effectivePath;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return "";
	}

	public static string GetPathEnd(string inputPath)
	{
		if (string.IsNullOrEmpty(inputPath))
		{
			return "";
		}
		return inputPath.Split("/")[^1];
	}

	public string GetSpriteTagFromInputPathGamepad(string inputPath)
	{
		if (string.IsNullOrEmpty(inputPath))
		{
			return "";
		}
		string key = inputPath.Split("/")[^1];
		if (inputPathToSpriteTagGamepad.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public string GetSpriteTagFromInputPathKeyboard(string inputPath)
	{
		if (string.IsNullOrEmpty(inputPath))
		{
			return "<sprite=124 tint=1>";
		}
		string[] array = inputPath.Split("/");
		string key = array[^1];
		if (array[0] == "<Mouse>" && inputPathToSpriteTagMouse.TryGetValue(key, out var value))
		{
			return value;
		}
		if (inputPathToSpriteTagKeyboard.TryGetValue(key, out var value2))
		{
			return value2;
		}
		return "<sprite=124 tint=1>";
	}
}
