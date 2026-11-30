using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.UI;

public class PauseMenuRebindButton : MonoBehaviour
{
	private InputAction inputAction;

	public string inputActionName;

	public LocalizedText inputDescriptionText;

	public string currentBindingPath;

	public Button rebindButton;

	public Button resetButton;

	[SerializeField]
	private UIPageHandler pageHandler;

	public Color defaultTextColor;

	public Color overriddenTextColor;

	public GameObject warning;

	public bool allowAxisBinding;

	private bool initialized;

	private void Awake()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		inputAction = InputSystem.actions.FindAction(inputActionName, false);
		((UnityEvent)rebindButton.onClick).AddListener((UnityAction)OnRebindClicked);
		((UnityEvent)resetButton.onClick).AddListener((UnityAction)OnResetClicked);
	}

	internal void UpdateBindingVisuals(PauseMenuRebindButton[] allButtons, InputScheme scheme)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		currentBindingPath = InputSpriteData.GetBindingPath(inputActionName, scheme, out var hasOverride);
		bool active = false;
		foreach (PauseMenuRebindButton pauseMenuRebindButton in allButtons)
		{
			if (!((Object)(object)pauseMenuRebindButton == (Object)(object)this) && ((Component)pauseMenuRebindButton).gameObject.activeInHierarchy && InputSpriteData.GetBindingPath(pauseMenuRebindButton.inputActionName, scheme, out var _) == currentBindingPath)
			{
				active = true;
			}
		}
		warning.SetActive(active);
		if (hasOverride)
		{
			((Graphic)inputDescriptionText.tmp).color = overriddenTextColor;
		}
		else
		{
			((Graphic)inputDescriptionText.tmp).color = defaultTextColor;
		}
	}

	public void Init(UIPageHandler pageHandler)
	{
		this.pageHandler = pageHandler;
	}

	private void OnRebindClicked()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		PauseMenuRebindKeyPage.inputAction = inputAction;
		PauseMenuRebindKeyPage.inputLocIndex = inputDescriptionText.index;
		PauseMenuRebindKeyPage.forcedInputScheme = InputHandler.GetCurrentUsedInputScheme();
		pageHandler.TransistionToPage<PauseMenuRebindKeyPage>();
	}

	private void OnResetClicked()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		InputActionRebindingExtensions.RemoveAllBindingOverrides(inputAction);
		Rebinding.SaveRebindingsToFile();
		RetrievableResourceSingleton<InputHandler>.Instance.InputSchemeChanged?.Invoke(InputHandler.GetCurrentUsedInputScheme());
	}

	public InputAction GetInputAction()
	{
		if (inputAction == null)
		{
			inputAction = InputSystem.actions.FindAction(inputActionName, false);
		}
		return inputAction;
	}
}
