using UnityEngine;
using UnityEngine.InputSystem;

namespace Portningsbolaget.Tools;

public static class InputUtility
{
	public static void RebindInputAction(string inputName, string controlScheme, KeyCode key)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!Application.isEditor)
		{
			InputAction val = InputSystem.actions.FindAction(inputName, false);
			if (val == null)
			{
				Debug.LogError((object)("Missing Input Action: " + inputName));
			}
			else
			{
				RebindInputAction(val, controlScheme, key);
			}
		}
	}

	public static void RebindInputAction(InputAction action, string controlScheme, KeyCode key)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (Application.isEditor)
		{
			return;
		}
		if (action == null)
		{
			Debug.LogError((object)"Missing Input Action");
			return;
		}
		int num = (int)key;
		string text = ((object)key/*cast due to constrained. prefix*/).ToString().ToLowerInvariant();
		if (num < 320 || num > 669)
		{
			text = "<Keyboard>/" + text;
		}
		else if (num < 330)
		{
			text = "<Mouse>/" + text;
		}
		else if (num < 510)
		{
			string text2 = text;
			text = "<Gamepad>/" + text2[text2.Length - 1] switch
			{
				'0' => "buttonSouth", 
				'1' => "buttonEast", 
				'2' => "buttonWest", 
				'3' => "buttonNorth", 
				'4' => "leftShoulder", 
				'5' => "rightShoulder", 
				'6' => "select", 
				'7' => "start", 
				_ => "ERROR", 
			};
		}
		Debug.Log((object)("Rebinding Input Action: " + action.name + " to " + text));
		BindingSyntax val = InputActionSetupExtensions.ChangeBindingWithGroup(action, controlScheme);
		val.WithPath(text);
	}
}
