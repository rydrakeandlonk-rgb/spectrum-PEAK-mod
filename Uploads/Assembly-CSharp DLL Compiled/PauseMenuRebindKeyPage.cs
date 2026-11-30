using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.UI;

public class PauseMenuRebindKeyPage : UIPage, INavigationPage
{
	private RebindingOperation rebindOperation;

	public GameObject dummyButton;

	internal static InputAction inputAction;

	internal static string inputLocIndex;

	public TextMeshProUGUI promptText;

	internal static InputScheme forcedInputScheme;

	private InputAction action_pause;

	private void Awake()
	{
		action_pause = InputSystem.actions.FindAction("Pause", false);
	}

	private void Update()
	{
		if (action_pause.WasPressedThisFrame() && rebindOperation != null && rebindOperation.started && !rebindOperation.completed)
		{
			rebindOperation.Cancel();
			rebindOperation.Dispose();
		}
	}

	public GameObject GetFirstSelectedGameObject()
	{
		return dummyButton;
	}

	public override void OnPageEnter()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		((UIPage)this).OnPageEnter();
		if (inputAction == null || inputAction.name == "Pause")
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < inputAction.bindings.Count; i++)
		{
			InputBinding val = inputAction.bindings[i];
			if (val.groups.Contains("Keyboard&Mouse") && (int)forcedInputScheme == 0)
			{
				num = i;
				break;
			}
			val = inputAction.bindings[i];
			if (val.groups.Contains("Gamepad") && (int)forcedInputScheme == 1)
			{
				num = i;
				break;
			}
		}
		inputAction.Disable();
		rebindOperation = InputActionRebindingExtensions.PerformInteractiveRebinding(inputAction, num).WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta")
			.WithControlsExcluding("<Gamepad>/Start")
			.WithControlsExcluding("<Gamepad>/leftStick/left")
			.WithControlsExcluding("<Gamepad>/leftStick/right")
			.WithControlsExcluding("<Gamepad>/leftStick/up")
			.WithControlsExcluding("<Gamepad>/leftStick/down")
			.WithControlsExcluding("<Gamepad>/rightStick/left")
			.WithControlsExcluding("<Gamepad>/rightStick/right")
			.WithControlsExcluding("<Gamepad>/rightStick/up")
			.WithControlsExcluding("<Gamepad>/rightStick/down")
			.WithControlsExcluding("<Keyboard>/leftMeta")
			.WithControlsExcluding("<Keyboard>/rightMeta")
			.WithControlsExcluding("<Keyboard>/contextMenu")
			.WithControlsExcluding("<Keyboard>/anyKey")
			.WithCancelingThrough("<Keyboard>/escape")
			.WithCancelingThrough("<Gamepad>/Start")
			.WithControlsExcluding("<Keyboard>/escape")
			.OnComplete((Action<RebindingOperation>)((RebindingOperation operation) =>
			{
				Completed();
			}))
			.OnCancel((Action<RebindingOperation>)((RebindingOperation operation) =>
			{
				Cancelled();
			}));
		if ((int)forcedInputScheme == 1)
		{
			rebindOperation = rebindOperation.WithControlsExcluding("<Keyboard>").WithControlsExcluding("<Mouse>");
		}
		else if ((int)forcedInputScheme == 0)
		{
			rebindOperation = rebindOperation.WithControlsExcluding("<Gamepad>");
		}
		rebindOperation.Start();
		((TMP_Text)promptText).text = LocalizedText.GetText("PROMPT_REBIND").Replace("@", LocalizedText.GetText(inputLocIndex));
	}

	private void Completed()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<InputBinding> enumerator = inputAction.bindings.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				InputBinding current = enumerator.Current;
				if (InputSpriteData.GetPathEnd(current.path) == InputSpriteData.GetPathEnd(rebindOperation.selectedControl.path))
				{
					InputActionRebindingExtensions.RemoveAllBindingOverrides(rebindOperation.action);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		rebindOperation.Dispose();
		inputAction.Enable();
		Rebinding.SaveRebindingsToFile();
		RetrievableResourceSingleton<InputHandler>.Instance.InputSchemeChanged?.Invoke(InputHandler.GetCurrentUsedInputScheme());
		((MonoBehaviour)this).StartCoroutine(ReturnRoutine());
	}

	private void Cancelled()
	{
		rebindOperation.Dispose();
		inputAction.Enable();
		((MonoBehaviour)this).StartCoroutine(ReturnRoutine());
	}

	private IEnumerator ReturnRoutine()
	{
		yield return null;
		base.pageHandler.TransistionToPage<PauseMenuControlsPage>();
	}

	public override void OnPageExit()
	{
		if (rebindOperation != null && rebindOperation.started && !rebindOperation.completed)
		{
			rebindOperation.Cancel();
			rebindOperation.Dispose();
		}
	}
}
