using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Zorro.ControllerSupport;
using Zorro.Core;

[DefaultExecutionOrder(-1000)]
public class UIInputHandler : Singleton<UIInputHandler>
{
	public static InputAction action_confirm;

	public static InputAction action_cancel;

	public static InputAction action_tabLeft;

	public static InputAction action_tabRight;

	public static InputAction action_navigateWheel;

	public bool confirmWasPressed;

	public bool cancelWasPressed;

	public bool tabLeftWasPressed;

	public bool tabRightWasPressed;

	internal static GameObject previouslySelectedControllerElement;

	public Vector2 wheelNavigationVector
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public void Initialize()
	{
		action_confirm = InputSystem.actions.FindAction("UIConfirm", false);
		action_cancel = InputSystem.actions.FindAction("UICancel", false);
		action_tabLeft = InputSystem.actions.FindAction("UITabLeft", false);
		action_tabRight = InputSystem.actions.FindAction("UITabRight", false);
		action_navigateWheel = InputSystem.actions.FindAction("NavigateWheel", false);
		InputHandler instance = RetrievableResourceSingleton<InputHandler>.Instance;
		instance.InputSchemeChanged = (Action<InputScheme>)Delegate.Combine(instance.InputSchemeChanged, new Action<InputScheme>(OnInputSchemeChanged));
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		InputHandler instance = RetrievableResourceSingleton<InputHandler>.Instance;
		instance.InputSchemeChanged = (Action<InputScheme>)Delegate.Remove(instance.InputSchemeChanged, new Action<InputScheme>(OnInputSchemeChanged));
	}

	private void Update()
	{
		Sample();
	}

	private void Sample()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		confirmWasPressed = action_confirm.WasPressedThisFrame();
		cancelWasPressed = action_cancel.WasPressedThisFrame();
		tabLeftWasPressed = action_tabLeft.WasPressedThisFrame();
		tabRightWasPressed = action_tabRight.WasPressedThisFrame();
		wheelNavigationVector = action_navigateWheel.ReadValue<Vector2>();
	}

	private void OnInputSchemeChanged(InputScheme scheme)
	{
	}

	public static bool ShouldUpdateSelection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 1)
		{
			return (Object)(object)EventSystem.current.currentSelectedGameObject == (Object)null;
		}
		return false;
	}

	public static void SetSelectedObject(GameObject obj)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 1)
		{
			EventSystem.current.SetSelectedGameObject(obj);
		}
	}

	private void Deselect()
	{
		EventSystem.current.SetSelectedGameObject((GameObject)null);
	}

	private void SelectPrevious()
	{
		EventSystem.current.SetSelectedGameObject(previouslySelectedControllerElement);
	}
}
