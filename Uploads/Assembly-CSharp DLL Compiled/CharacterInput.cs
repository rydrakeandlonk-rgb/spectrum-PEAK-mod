using UnityEngine;
using UnityEngine.InputSystem;
using Zorro.ControllerSupport;

public class CharacterInput : MonoBehaviour
{
	public InputActionAsset actions;

	public static InputAction action_move;

	public static InputAction action_moveForward;

	public static InputAction action_moveBackward;

	public static InputAction action_moveLeft;

	public static InputAction action_moveRight;

	public static InputAction action_look;

	public static InputAction action_jump;

	public static InputAction action_sprint;

	public static InputAction action_sprintToggle;

	public static InputAction action_interact;

	public static InputAction action_drop;

	public static InputAction action_crouch;

	public static InputAction action_crouchToggle;

	public static InputAction action_usePrimary;

	public static InputAction action_useSecondary;

	public static InputAction action_scroll;

	public static InputAction action_emote;

	public static InputAction action_ping;

	public static InputAction action_pause;

	public static InputAction action_scrollBackward;

	public static InputAction action_scrollForward;

	public static InputAction action_selectSlotForward;

	public static InputAction action_selectSlotBackward;

	public static InputAction action_unselectSlot;

	public static InputAction action_selectBackpack;

	public static InputAction[] hotbarActions = new InputAction[9];

	public static InputAction push_to_talk;

	public Vector2 movementInput;

	public Vector2 lookInput;

	public float scrollInput;

	public bool crouchIsPressed;

	public bool crouchWasPressed;

	public bool crouchToggleWasPressed;

	public bool sprintIsPressed;

	public bool sprintToggleIsPressed;

	public bool sprintWasPressed;

	public bool sprintToggleWasPressed;

	public bool pauseWasPressed;

	public bool jumpWasPressed;

	public bool jumpIsPressed;

	public bool interactWasPressed;

	public bool interactIsPressed;

	public bool interactWasReleased;

	public bool dropWasPressed;

	public bool dropIsPressed;

	public bool dropWasReleased;

	public bool usePrimaryWasPressed;

	public bool usePrimaryIsPressed;

	public bool usePrimaryWasReleased;

	public bool useSecondaryWasPressed;

	public bool useSecondaryIsPressed;

	public bool useSecondaryWasReleased;

	public bool pingWasPressed;

	public bool selectSlotForwardWasPressed;

	public bool selectSlotBackwardWasPressed;

	public bool unselectSlotWasPressed;

	public bool selectBackpackWasPressed;

	public bool scrollBackwardWasPressed;

	public bool scrollForwardWasPressed;

	public bool scrollBackwardIsPressed;

	public bool scrollForwardIsPressed;

	public bool emoteIsPressed;

	public bool spectateLeftWasPressed;

	public bool spectateRightWasPressed;

	public bool pushToTalkPressed;

	public bool itemSwitchBlocked;

	public void Init()
	{
		Rebinding.LoadRebindingsFromFile();
		action_pause = InputSystem.actions.FindAction("Pause", false);
		action_move = InputSystem.actions.FindAction("Move", false);
		action_moveForward = InputSystem.actions.FindAction("MoveForward", false);
		action_moveBackward = InputSystem.actions.FindAction("MoveBackward", false);
		action_moveLeft = InputSystem.actions.FindAction("MoveLeft", false);
		action_moveRight = InputSystem.actions.FindAction("MoveRight", false);
		action_look = InputSystem.actions.FindAction("Look", false);
		action_jump = InputSystem.actions.FindAction("Jump", false);
		action_sprint = InputSystem.actions.FindAction("Sprint", false);
		action_sprintToggle = InputSystem.actions.FindAction("SprintToggle", false);
		action_interact = InputSystem.actions.FindAction("Interact", false);
		action_drop = InputSystem.actions.FindAction("Drop", false);
		action_crouch = InputSystem.actions.FindAction("Crouch", false);
		action_crouchToggle = InputSystem.actions.FindAction("CrouchToggle", false);
		action_usePrimary = InputSystem.actions.FindAction("UsePrimary", false);
		action_useSecondary = InputSystem.actions.FindAction("UseSecondary", false);
		action_scroll = InputSystem.actions.FindAction("Scroll", false);
		push_to_talk = InputSystem.actions.FindAction("PushToTalk", false);
		action_emote = InputSystem.actions.FindAction("Emote", false);
		action_ping = InputSystem.actions.FindAction("Ping", false);
		for (int i = 0; i < hotbarActions.Length; i++)
		{
			hotbarActions[i] = InputSystem.actions.FindAction($"Hotbar{i + 1}", false);
		}
		action_selectSlotForward = InputSystem.actions.FindAction("SelectSlotForward", false);
		action_selectSlotBackward = InputSystem.actions.FindAction("SelectSlotBackward", false);
		action_unselectSlot = InputSystem.actions.FindAction("UnselectSlot", false);
		action_selectBackpack = InputSystem.actions.FindAction("SelectBackpack", false);
		action_scrollBackward = InputSystem.actions.FindAction("ScrollBackward", false);
		action_scrollForward = InputSystem.actions.FindAction("ScrollForward", false);
	}

	public bool SelectSlotWasPressed(int key)
	{
		return HotbarKeyWasPressed(key);
	}

	public bool SelectSlotIsPressed(int key)
	{
		return HotbarKeyIsPressed(key);
	}

	public bool HotbarKeyWasPressed(int key)
	{
		if (itemSwitchBlocked)
		{
			return false;
		}
		if (key < 0 || key >= hotbarActions.Length)
		{
			return false;
		}
		return hotbarActions[key].WasPressedThisFrame();
	}

	public bool HotbarKeyIsPressed(int key)
	{
		if (itemSwitchBlocked)
		{
			return false;
		}
		if (key < 0 || key >= hotbarActions.Length)
		{
			return false;
		}
		return hotbarActions[key].IsPressed();
	}

	internal void Sample(bool playerMovementActive)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		ResetInput();
		pauseWasPressed = action_pause.WasPressedThisFrame();
		interactWasPressed = action_interact.WasPressedThisFrame();
		interactIsPressed = action_interact.IsPressed();
		interactWasReleased = action_interact.WasReleasedThisFrame();
		emoteIsPressed = action_emote.IsPressed();
		if (playerMovementActive)
		{
			movementInput = Vector2.ClampMagnitude(GetMovementInput(), 1f);
			sprintWasPressed = action_sprint.WasPressedThisFrame();
			sprintIsPressed = action_sprint.IsPressed();
			sprintToggleIsPressed = action_sprintToggle.IsPressed();
			sprintToggleWasPressed = action_sprintToggle.WasPressedThisFrame();
			jumpWasPressed = action_jump.WasPressedThisFrame();
			jumpIsPressed = action_jump.IsPressed();
			dropWasPressed = action_drop.WasPressedThisFrame();
			dropIsPressed = action_drop.IsPressed();
			dropWasReleased = action_drop.WasReleasedThisFrame();
			lookInput = action_look.ReadValue<Vector2>();
			scrollBackwardWasPressed = action_scrollBackward.WasPressedThisFrame();
			scrollForwardWasPressed = action_scrollForward.WasPressedThisFrame();
			scrollBackwardIsPressed = action_scrollBackward.IsPressed();
			scrollForwardIsPressed = action_scrollForward.IsPressed();
			scrollInput = action_scroll.ReadValue<float>();
			usePrimaryWasPressed = action_usePrimary.WasPressedThisFrame();
			usePrimaryIsPressed = action_usePrimary.IsPressed();
			usePrimaryWasReleased = action_usePrimary.WasReleasedThisFrame();
			useSecondaryWasPressed = action_useSecondary.WasPressedThisFrame();
			useSecondaryIsPressed = action_useSecondary.IsPressed();
			useSecondaryWasReleased = action_useSecondary.WasReleasedThisFrame();
			crouchWasPressed = action_crouch.WasPressedThisFrame();
			crouchIsPressed = action_crouch.IsPressed();
			crouchToggleWasPressed = action_crouchToggle.WasPressedThisFrame();
			if ((int)InputHandler.GetCurrentUsedInputScheme() == 0)
			{
				spectateLeftWasPressed = HotbarKeyWasPressed(0);
				spectateRightWasPressed = HotbarKeyWasPressed(1);
			}
			else
			{
				spectateLeftWasPressed = action_selectSlotBackward.WasPressedThisFrame();
				spectateRightWasPressed = action_selectSlotForward.WasPressedThisFrame();
			}
			selectBackpackWasPressed = action_selectBackpack.WasPerformedThisFrame();
			pingWasPressed = action_ping.WasPressedThisFrame();
			pushToTalkPressed = push_to_talk.IsPressed();
			if (pushToTalkPressed)
			{
				scrollBackwardWasPressed = false;
				scrollForwardWasPressed = false;
				scrollBackwardIsPressed = false;
				scrollForwardIsPressed = false;
			}
			unselectSlotWasPressed = action_unselectSlot.WasPressedThisFrame() && !itemSwitchBlocked;
		}
		selectSlotForwardWasPressed = action_selectSlotForward.WasPressedThisFrame() && !itemSwitchBlocked;
		selectSlotBackwardWasPressed = action_selectSlotBackward.WasPressedThisFrame() && !itemSwitchBlocked;
		unselectSlotWasPressed = action_unselectSlot.WasPressedThisFrame() && !itemSwitchBlocked;
	}

	private Vector2 GetMovementInput()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 1)
		{
			return action_move.ReadValue<Vector2>();
		}
		Vector2 val = Vector2.zero;
		if (action_moveForward.IsPressed())
		{
			val += Vector2.up;
		}
		if (action_moveBackward.IsPressed())
		{
			val -= Vector2.up;
		}
		if (action_moveRight.IsPressed())
		{
			val += Vector2.right;
		}
		if (action_moveLeft.IsPressed())
		{
			val -= Vector2.right;
		}
		return val;
	}

	internal void SampleAlways()
	{
	}

	internal void ResetInput()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		lookInput = Vector2.zero;
		movementInput = Vector2.zero;
		sprintIsPressed = false;
		jumpWasPressed = false;
		jumpIsPressed = false;
		useSecondaryIsPressed = false;
		useSecondaryWasPressed = false;
		useSecondaryWasReleased = false;
		usePrimaryWasPressed = false;
		usePrimaryIsPressed = false;
		usePrimaryWasReleased = false;
		interactWasPressed = false;
		interactIsPressed = false;
		interactWasReleased = false;
		dropWasPressed = false;
		dropIsPressed = false;
		dropWasReleased = false;
		sprintWasPressed = false;
		sprintToggleWasPressed = false;
		crouchWasPressed = false;
		crouchToggleWasPressed = false;
		crouchIsPressed = false;
		emoteIsPressed = false;
	}
}
