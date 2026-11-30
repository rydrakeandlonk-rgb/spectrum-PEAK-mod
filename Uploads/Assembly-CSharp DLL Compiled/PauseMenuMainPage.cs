using Peak;
using Photon.Pun;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Settings;
using Zorro.UI;
using Zorro.UI.Modal;

public class PauseMenuMainPage : UIPage, INavigationPage
{
	[SerializeField]
	private Button m_quitButton;

	[SerializeField]
	private Button m_settingsButton;

	[SerializeField]
	private Button m_resumeButton;

	[SerializeField]
	private Button m_accoladesButton;

	[SerializeField]
	private Button m_controllsButton;

	[SerializeField]
	private Button m_inviteButton;

	[SerializeField]
	private GameObject m_CopyIcon;

	[SerializeField]
	private GameObject m_HiddenIcon;

	public MenuWindow confirmWindow;

	[SerializeField]
	private Button m_confirmOkButton;

	[SerializeField]
	private Button m_confirmCancelButton;

	public LocalizedText confirmText;

	public TextMeshProUGUI roomCode;

	public Button copyRoomCodeButton;

	private HideRoomCodeSetting m_hideRoomCodeSetting;

	private string m_roomCode;

	public Button resumeButton => m_resumeButton;

	private void Awake()
	{
		SetupRoomCode();
	}

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		((UnityEvent)m_quitButton.onClick).AddListener((UnityAction)OnQuitClicked);
		((UnityEvent)m_settingsButton.onClick).AddListener((UnityAction)OnSettingsClicked);
		((UnityEvent)m_resumeButton.onClick).AddListener((UnityAction)OnResumeClicked);
		((UnityEvent)m_accoladesButton.onClick).AddListener((UnityAction)OnAccoladesClicked);
		((UnityEvent)m_controllsButton.onClick).AddListener((UnityAction)OnControlsClicked);
		((UnityEvent)m_inviteButton.onClick).AddListener((UnityAction)InviteFriendsClicked);
		((UnityEvent)m_confirmCancelButton.onClick).AddListener((UnityAction)ConfirmCancel);
		m_CopyIcon.SetActive(true);
		m_HiddenIcon.SetActive(false);
		if (PhotonNetwork.OfflineMode)
		{
			Navigation navigation = ((Selectable)resumeButton).navigation;
			navigation.selectOnDown = (Selectable)(object)m_accoladesButton;
			((Selectable)resumeButton).navigation = navigation;
		}
	}

	private void OnEnable()
	{
		((Component)m_inviteButton).gameObject.SetActive(!PhotonNetwork.OfflineMode);
		UpdateRoomCodeButton();
	}

	private void OnDisable()
	{
		if (confirmWindow.isOpen)
		{
			confirmWindow.Close();
		}
		if (Modal.IsOpen)
		{
			Modal.CloseModal();
		}
	}

	private void SetupRoomCode()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.OfflineMode)
		{
			((Component)copyRoomCodeButton).gameObject.SetActive(false);
			((Behaviour)roomCode).enabled = false;
			return;
		}
		((UnityEvent)copyRoomCodeButton.onClick).AddListener((UnityAction)CopyRoomCode);
		((Component)copyRoomCodeButton).gameObject.SetActive(true);
		Navigation navigation = ((Selectable)copyRoomCodeButton).navigation;
		navigation.selectOnDown = (Selectable)(object)m_resumeButton;
		((Selectable)copyRoomCodeButton).navigation = navigation;
		navigation = ((Selectable)m_resumeButton).navigation;
		navigation.selectOnUp = (Selectable)(object)copyRoomCodeButton;
		((Selectable)m_resumeButton).navigation = navigation;
		m_roomCode = PhotonNetwork.CurrentRoom.Name;
		m_hideRoomCodeSetting = GameHandler.Instance.SettingsHandler.GetSetting<HideRoomCodeSetting>();
	}

	private void UpdateRoomCodeButton()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if (!PhotonNetwork.OfflineMode)
		{
			((Component)copyRoomCodeButton).gameObject.SetActive(true);
			((Behaviour)roomCode).enabled = true;
			if ((int)((EnumSetting<OffOnMode>)(object)m_hideRoomCodeSetting).Value == 1)
			{
				((TMP_Text)roomCode).text = LocalizedText.GetText("COPYCODE");
				return;
			}
			((TMP_Text)roomCode).text = m_roomCode;
			m_HiddenIcon.SetActive(false);
		}
	}

	private void InviteFriendsClicked()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (GameHandler.GetService<SteamLobbyHandler>().InSteamLobby(out var lobbyID))
		{
			SteamFriends.ActivateGameOverlayInviteDialog(lobbyID);
		}
	}

	private void OnControlsClicked()
	{
		base.pageHandler.TransistionToPage<PauseMenuControlsPage>();
	}

	private void OnAccoladesClicked()
	{
		base.pageHandler.TransistionToPage<PauseMenuAccoladesPage>();
	}

	private void OnResumeClicked()
	{
		((Component)base.pageHandler).gameObject.SetActive(false);
	}

	private void OnSettingsClicked()
	{
		base.pageHandler.TransistionToPage<PauseMenuSettingsMenuPage>();
	}

	private void OnQuitClicked()
	{
		OpenQuitConfirmWindow();
	}

	private void OpenQuitConfirmWindow()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		confirmWindow.Open();
		if (Quicksave.Exists && MapHandler.Exists)
		{
			confirmText.SetTextLocalized("LEAVE_GAME_CONFIRM_QUICKSAVE");
		}
		else
		{
			confirmText.SetTextLocalized("LEAVE_GAME_CONFIRM");
		}
		((UnityEventBase)m_confirmOkButton.onClick).RemoveAllListeners();
		((UnityEvent)m_confirmOkButton.onClick).AddListener((UnityAction)Quit);
		((UnityEventBase)m_confirmCancelButton.onClick).RemoveAllListeners();
		((UnityEvent)m_confirmCancelButton.onClick).AddListener((UnityAction)ConfirmCancel);
		((Selectable)m_confirmCancelButton).Select();
	}

	public void OpenKickConfirmWindow(string playerName, out Button ok, out Button cancel)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		confirmWindow.Open();
		confirmText.SetText(LocalizedText.GetText("MODAL_KICK_PROMPT").Replace("#", playerName));
		confirmWindow.SetInputActive(active: true);
		((UnityEventBase)m_confirmOkButton.onClick).RemoveAllListeners();
		((UnityEvent)m_confirmOkButton.onClick).AddListener((UnityAction)ConfirmCancel);
		((UnityEventBase)m_confirmCancelButton.onClick).RemoveAllListeners();
		((UnityEvent)m_confirmCancelButton.onClick).AddListener((UnityAction)ConfirmCancel);
		((Selectable)m_confirmCancelButton).Select();
		ok = m_confirmOkButton;
		cancel = m_confirmCancelButton;
	}

	private void ConfirmCancel()
	{
		confirmWindow.Close();
	}

	private void Quit()
	{
		confirmWindow.Close();
		((Component)base.pageHandler).gameObject.SetActive(false);
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<DisconnectingState>(false);
		NetworkConnector.LeaveRoom();
	}

	public GameObject GetFirstSelectedGameObject()
	{
		return ((Component)m_resumeButton).gameObject;
	}

	private void CopyRoomCode()
	{
		GUIUtility.systemCopyBuffer = m_roomCode;
	}
}
