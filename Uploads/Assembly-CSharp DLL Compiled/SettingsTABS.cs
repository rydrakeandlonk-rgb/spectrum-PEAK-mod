using UnityEngine.InputSystem;
using Zorro.UI;

public class SettingsTABS : TABS<SettingsTABSButton>
{
	public SharedSettingsMenu SettingsMenu;

	public InputActionReference RightAction;

	public InputActionReference LeftAction;

	public override void OnSelected(SettingsTABSButton button)
	{
		SettingsMenu.ShowSettings(button.category);
	}

	private void OnEnable()
	{
		InputActionReference rightAction = RightAction;
		if (rightAction != null)
		{
			InputAction action = rightAction.action;
			if (action != null)
			{
				action.Enable();
			}
		}
		InputActionReference leftAction = LeftAction;
		if (leftAction != null)
		{
			InputAction action2 = leftAction.action;
			if (action2 != null)
			{
				action2.Enable();
			}
		}
	}

	private void Update()
	{
		if (RightAction.action.WasPressedThisFrame())
		{
			base.SelectNext();
		}
		else if (LeftAction.action.WasPressedThisFrame())
		{
			base.SelectPrevious();
		}
	}
}
