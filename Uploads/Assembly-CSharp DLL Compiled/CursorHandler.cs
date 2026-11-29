using UnityEngine;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.UI.Modal;

public class CursorHandler : Singleton<CursorHandler>
{
	public bool isMenuScene;

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)InputHandler.GetCurrentUsedInputScheme() != 0 || (!isMenuScene && !DebugUIHandler.IsOpen && (!((Object)(object)GUIManager.instance != (Object)null) || (!GUIManager.instance.windowShowingCursor && !GUIManager.instance.wheelActive)) && !Modal.IsOpen))
		{
			Cursor.lockState = (CursorLockMode)1;
			Cursor.visible = false;
		}
		else
		{
			Cursor.lockState = (CursorLockMode)0;
			Cursor.visible = true;
		}
	}
}
