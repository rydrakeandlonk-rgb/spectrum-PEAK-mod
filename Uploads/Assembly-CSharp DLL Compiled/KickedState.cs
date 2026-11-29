using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zorro.Core;
using Zorro.UI.Modal;

public class KickedState : ConnectionState
{
	private const string ModalTitleKey = "MODAL_KICKED_TITLE";

	private const string ModalBodyKey = "MODAL_KICKED_BODY";

	public static void DisplayModal()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0063: Expected Obj, but got Unknown
		LoadingScreenHandler.KillCurrentLoadingScreen();
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_KICKED_TITLE"), LocalizedText.GetText("MODAL_KICKED_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)(() =>
			{
			}))
		}), (Action)null);
	}

	public override void Enter()
	{
		((StateMachineState<ConnectionState>)this).Enter();
		Debug.Log((object)"Getting booted!!");
		Player.LeaveCurrentGame();
		SceneManager.LoadScene("Title");
	}
}
