using System;
using Peak.Network;
using Photon.Pun;
using UnityEngine;
using Zorro.UI;
using Zorro.UI.Modal;

public class JoinRoomPun : MonoBehaviourPunCallbacks
{
	[SerializeField]
	private MainMenuJoinRoomPage m_page;

	public override void OnJoinRoomFailed(short returnCode, string message)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got Unknown
		((MonoBehaviourPunCallbacks)this).OnJoinRoomFailed(returnCode, message);
		Debug.LogError((object)("Failed to join Photon Room " + m_page.roomInput.text.ToUpper() + " in region " + PhotonNetwork.CloudRegion + ", " + $"Error: [{returnCode}] {message}"));
		NetworkingUtilities.EnteringRoom = false;
		string text = LocalizedText.GetText("LOBBYFAILEDTOJOIN");
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(text, returnCode switch
		{
			32758 => LocalizedText.GetText("LOBBYDOESNOTEXIST"), 
			32765 => LocalizedText.GetText("LOBBYFULL"), 
			32752 => LocalizedText.GetText("MODAL_KICKED_BODY"), 
			_ => LocalizedText.GetText("LOBBYERRORUNKNOWN"), 
		}), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)(() =>
			{
				((PageBase)m_page).OnPageEnter();
			}))
		}), (Action)null);
	}
}
