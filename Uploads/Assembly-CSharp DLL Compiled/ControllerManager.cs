using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class ControllerManager
{
	public bool gamepadAttached;

	public void Init()
	{
		InputSystem.onDeviceChange += OnDeviceChange;
		UpdateGamepadUsage();
	}

	public void Destroy()
	{
		InputSystem.onDeviceChange -= OnDeviceChange;
	}

	private void OnDeviceChange(InputDevice device, InputDeviceChange change)
	{
		UpdateGamepadUsage();
	}

	private void UpdateGamepadUsage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<InputDevice> enumerator = InputSystem.devices.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is Gamepad)
				{
					gamepadAttached = true;
					return;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		gamepadAttached = false;
	}
}
