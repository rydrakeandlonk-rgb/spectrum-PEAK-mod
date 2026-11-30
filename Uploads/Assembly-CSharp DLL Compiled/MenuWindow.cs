using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;

public class MenuWindow : MonoBehaviour, INavigationContainer
{
	public static List<MenuWindow> AllActiveWindows = new List<MenuWindow>();

	public virtual bool openOnStart => true;

	public virtual bool selectOnOpen => true;

	public virtual Selectable objectToSelectOnOpen => null;

	public virtual bool closeOnPause => false;

	public virtual bool closeOnUICancel => false;

	public virtual bool blocksPlayerInput => true;

	public virtual bool showCursorWhileOpen => true;

	public virtual bool autoHideOnClose => true;

	public bool isOpen { get; private set; }

	public bool inputActive { get; private set; }

	public bool initialized { get; private set; }

	public virtual GameObject panel => ((Component)this).gameObject;

	protected virtual void Start()
	{
		if (!isOpen)
		{
			if (openOnStart)
			{
				Open();
			}
			else
			{
				StartClosed();
			}
		}
	}

	protected virtual void Update()
	{
		if (isOpen)
		{
			INavigationContainer.PushActive((INavigationContainer)(object)this);
		}
		TestCloseViaInput();
	}

	private void TestCloseViaInput()
	{
		if (inputActive)
		{
			if (closeOnPause && Object.op_Implicit((Object)(object)Character.localCharacter) && Character.localCharacter.input.pauseWasPressed)
			{
				Close();
				Character.localCharacter.input.pauseWasPressed = false;
			}
			else if (closeOnUICancel && Singleton<UIInputHandler>.Instance.cancelWasPressed)
			{
				Close();
				Singleton<UIInputHandler>.Instance.cancelWasPressed = false;
			}
		}
	}

	protected virtual void Initialize()
	{
	}

	internal virtual void Open()
	{
		isOpen = true;
		if (!AllActiveWindows.Contains(this))
		{
			AllActiveWindows.Add(this);
		}
		Show();
		if (!initialized)
		{
			Initialize();
			initialized = true;
		}
		OnOpen();
		if (selectOnOpen)
		{
			SelectStartingElement();
		}
		SetInputActive(active: true);
	}

	protected virtual void OnOpen()
	{
	}

	private void OnDestroy()
	{
		if (AllActiveWindows.Contains(this))
		{
			AllActiveWindows.Remove(this);
		}
	}

	public static void CloseAllWindows()
	{
		for (int num = AllActiveWindows.Count - 1; num >= 0; num--)
		{
			if ((Object)(object)AllActiveWindows[num] != (Object)null)
			{
				AllActiveWindows[num].ForceClose();
			}
		}
	}

	internal void StartClosed()
	{
		isOpen = false;
		SetInputActive(active: false);
		panel.SetActive(false);
	}

	internal void Close()
	{
		isOpen = false;
		if (AllActiveWindows.Contains(this))
		{
			AllActiveWindows.Remove(this);
		}
		OnClose();
		SetInputActive(active: false);
		if (autoHideOnClose)
		{
			Hide();
		}
	}

	internal void ForceClose()
	{
		Close();
	}

	protected virtual void OnClose()
	{
	}

	public void Show()
	{
		panel.SetActive(true);
	}

	public void Hide()
	{
		panel.SetActive(false);
	}

	public void SetInputActive(bool active)
	{
		inputActive = active;
	}

	private void SelectStartingElement()
	{
		UIInputHandler.SetSelectedObject(((Object)(object)objectToSelectOnOpen == (Object)null) ? null : ((Component)objectToSelectOnOpen).gameObject);
	}

	public int GetContainerPriority()
	{
		return 1;
	}

	public GameObject GetDefaultSelection()
	{
		if ((Object)(object)objectToSelectOnOpen == (Object)null)
		{
			return null;
		}
		return ((Component)objectToSelectOnOpen).gameObject;
	}

	public bool IsValidSelection(GameObject selection)
	{
		return selection.activeInHierarchy;
	}
}
