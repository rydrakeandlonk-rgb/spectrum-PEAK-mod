using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.UI;

public class PauseMenuControlsPage : UIPage, IHaveParentPage, INavigationPage
{
	public Button backButton;

	public Button restoreAllButton;

	private PauseMenuRebindButton[] controlsMenuButtons;

	public Transform controlsMenuButtonsParent;

	private bool initializedButtons;

	public GameObject[] keyboardOnlyObjects;

	public GameObject[] controllerOnlyObjects;

	private void Awake()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		Rebinding.LoadRebindingsFromFile();
		((UnityEvent)restoreAllButton.onClick).AddListener((UnityAction)OnResetClicked);
	}

	private void OnResetClicked()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		InputActionRebindingExtensions.RemoveAllBindingOverrides((IInputActionCollection2)(object)InputSystem.actions);
		RetrievableResourceSingleton<InputHandler>.Instance.InputSchemeChanged?.Invoke(InputHandler.GetCurrentUsedInputScheme());
		Rebinding.SaveRebindingsToFile();
	}

	private void OnEnable()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		InitButtons();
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if ((int)scheme == 0)
		{
			GameObject[] array = keyboardOnlyObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			array = controllerOnlyObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
		}
		else if ((int)scheme == 1)
		{
			GameObject[] array = keyboardOnlyObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = controllerOnlyObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
		}
		InitButtonBindingVisuals(scheme);
		Transform transform = ((Component)this).transform;
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(object)((transform is RectTransform) ? transform : null));
	}

	private void InitButtons()
	{
		if ((Object)(object)base.pageHandler == (Object)null)
		{
			base.pageHandler = ((Component)this).GetComponentInParent<UIPageHandler>();
		}
		if (!initializedButtons)
		{
			controlsMenuButtons = ((Component)controlsMenuButtonsParent).GetComponentsInChildren<PauseMenuRebindButton>(true);
			initializedButtons = true;
		}
	}

	private void InitButtonBindingVisuals(InputScheme scheme)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < controlsMenuButtons.Length; i++)
		{
			controlsMenuButtons[i].Init(base.pageHandler);
			controlsMenuButtons[i].UpdateBindingVisuals(controlsMenuButtons, scheme);
		}
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)backButton.onClick).AddListener((UnityAction)BackClicked);
	}

	private void BackClicked()
	{
		base.pageHandler.TransistionToPage<PauseMenuMainPage>();
	}

	public (UIPage, PageTransistion) GetParentPage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		return (base.pageHandler.GetPage<PauseMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
	}

	public GameObject GetFirstSelectedGameObject()
	{
		if (controlsMenuButtons.Length != 0)
		{
			for (int i = 0; i < controlsMenuButtons.Length; i++)
			{
				if (((Component)controlsMenuButtons[i]).gameObject.activeInHierarchy)
				{
					return ((Component)controlsMenuButtons[i]).gameObject;
				}
			}
		}
		return ((Component)backButton).gameObject;
	}
}
