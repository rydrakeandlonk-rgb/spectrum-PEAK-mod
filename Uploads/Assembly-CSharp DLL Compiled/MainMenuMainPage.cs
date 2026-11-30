using System;
using System.Collections.Generic;
using Peak;
using Peak.Network;
using Photon.Pun;
using Portningsbolaget;
using Portningsbolaget.EOSCommon;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Settings;
using Zorro.UI;
using Zorro.UI.Modal;

public class MainMenuMainPage : UIPage, INavigationPage
{
	[SerializeField]
	private Button m_playButton;

	[SerializeField]
	private Button m_continueButton;

	[SerializeField]
	private Button m_joinButton;

	[SerializeField]
	private Button m_soloButton;

	[SerializeField]
	private Button m_settingsButton;

	[SerializeField]
	private Button m_creditsButton;

	[SerializeField]
	private Button m_quitButton;

	private Sanction m_currenSanction;

	private bool m_hasAcknowledgedSanctionModal;

	private bool m_isAppealing;

	private RestrictedReason m_restrictedCommunicationReason;

	public Button PlayButton => m_playButton;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		((UnityEvent)m_playButton.onClick).AddListener((UnityAction)PlayClicked);
		((UnityEvent)m_settingsButton.onClick).AddListener((UnityAction)SettingsClicked);
		SetUpContinueButton();
		Button joinButton = m_joinButton;
		if (joinButton != null)
		{
			((UnityEvent)joinButton.onClick).AddListener((UnityAction)JoinClicked);
		}
		NetworkingUtilities.EnteringRoom = false;
		NetworkingUtilities.ConnectToNetwork();
		GameHandler.GetService<RichPresenceService>().SetState(RichPresenceState.Status_MainMenu);
		UserManager.OnSanctionsChanged = (Action)Delegate.Combine(UserManager.OnSanctionsChanged, new Action(HandleSanctions));
	}

	private void Update()
	{
		if (!m_hasAcknowledgedSanctionModal)
		{
			ShowSanctionModal();
		}
	}

	public override void OnPageEnter()
	{
		((UIPage)this).OnPageEnter();
		HandleSanctions();
	}

	private void HandleSanctions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		Sanction mostSevereSanction = UserManager.GetMostSevereSanction();
		if ((int)mostSevereSanction.Action == 0)
		{
			SetUpContinueButton();
			((Component)m_joinButton).gameObject.SetActive(true);
			((Component)m_playButton).gameObject.SetActive(true);
			((Component)m_soloButton).gameObject.SetActive(true);
			m_hasAcknowledgedSanctionModal = true;
			return;
		}
		if ((int)mostSevereSanction.Action == 2)
		{
			((Component)m_continueButton).gameObject.SetActive(false);
			((Component)m_joinButton).gameObject.SetActive(false);
			((Component)m_playButton).gameObject.SetActive(false);
			((Component)m_soloButton).gameObject.SetActive(false);
		}
		if ((int)mostSevereSanction.Action == 1)
		{
			((Component)m_soloButton).gameObject.SetActive(true);
			((Component)m_continueButton).gameObject.SetActive(false);
			((Component)m_joinButton).gameObject.SetActive(false);
			((Component)m_playButton).gameObject.SetActive(false);
		}
		if (mostSevereSanction.Action != m_currenSanction.Action)
		{
			m_hasAcknowledgedSanctionModal = false;
		}
		m_currenSanction = mostSevereSanction;
	}

	private void ShowSanctionModal()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0165: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		if (Modal.IsOpen)
		{
			return;
		}
		SanctionAction action = m_currenSanction.Action;
		string text = default;
		if ((int)action != 1)
		{
			if ((int)action == 2)
			{
				text = LocalizedText.GetText("SANCTION_GAMEACCESS_TITLE");
			}
			else
			{
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(action);
			}
		}
		else
		{
			text = LocalizedText.GetText("SANCTION_MATCHMAKING_TITLE");
		}
		string text2 = text;
		action = m_currenSanction.Action;
		if ((int)action != 1)
		{
			if ((int)action == 2)
			{
				text = LocalizedText.GetText("SANCTION_GAMEACCESS_SUBTITLE");
			}
			else
			{
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(action);
			}
		}
		else
		{
			text = LocalizedText.GetText("SANCTION_MATCHMAKING_SUBTITLE");
		}
		string text3 = text;
		string text4 = LocalizedText.GetText("SANCTION_BANNEDUNTIL");
		string text5 = LocalizedText.GetText("SANCTION_PERMANENT");
		string text6 = m_currenSanction.ExireDateToLocalISO();
		string text7 = ((m_currenSanction.TimeExpires == 0L) ? text5 : text6);
		List<Option> list = new List<Option>();
		list.Add(new Option(LocalizedText.GetText("OK"), (Action)(() =>
		{
			m_hasAcknowledgedSanctionModal = true;
		})));
		if (!UserManager.HasSentAppealThisSession)
		{
			list.Add(new Option(LocalizedText.GetText("APPEAL"), (Action)(() =>
			{
				m_hasAcknowledgedSanctionModal = true;
				if (!m_isAppealing)
				{
					HandleAppeal();
				}
			})));
		}
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(text2, text3 + ".\n" + text4 + ": " + text7 + "\n"), (ModalContentOption)new ModalButtonsOption(list.ToArray()), (Action)null);
	}

	private void HandleAppeal()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00ce: Expected Obj, but got Unknown
		m_isAppealing = true;
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("APPEAL_SEND_TITLE"), LocalizedText.GetText("APPEAL_SEND_SUBTITLE")), (ModalContentOption)(object)new VerticalModalButtonsOption(new Option[5]
		{
			new Option(LocalizedText.GetText("APPEAL_INCORRECT_SANCTION"), (Action)(() =>
			{
				UserManager.SendAppeal(m_currenSanction.ReferenceId, 1);
				m_isAppealing = false;
			})),
			new Option(LocalizedText.GetText("APPEAL_FOR_FORGIVENESS"), (Action)(() =>
			{
				UserManager.SendAppeal(m_currenSanction.ReferenceId, 4);
				m_isAppealing = false;
			})),
			new Option(LocalizedText.GetText("APPEAL_COMPROMISED_ACCOUNT"), (Action)(() =>
			{
				UserManager.SendAppeal(m_currenSanction.ReferenceId, 2);
				m_isAppealing = false;
			})),
			new Option(LocalizedText.GetText("APPEAL_UNFAIR_PUNISHMENT"), (Action)(() =>
			{
				UserManager.SendAppeal(m_currenSanction.ReferenceId, 3);
				m_isAppealing = false;
			})),
			new Option(LocalizedText.GetText("CANCEL"), (Action)(() =>
			{
				m_isAppealing = false;
			}))
		}), (Action)null);
	}

	private void SetUpContinueButton()
	{
		Quicksave.TryLoadSave((bool hasValidQuicksave) =>
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			hasValidQuicksave = hasValidQuicksave && Quicksave.Exists;
			((Component)m_continueButton).gameObject.SetActive(hasValidQuicksave);
			Debug.Log((object)$"Has Valid Quicksave: {hasValidQuicksave}");
			Navigation navigation = ((Selectable)m_playButton).navigation;
			navigation.selectOnUp = (Selectable)(object)(hasValidQuicksave ? m_continueButton : m_quitButton);
			((Selectable)m_playButton).navigation = navigation;
			navigation = ((Selectable)m_quitButton).navigation;
			navigation.selectOnDown = (Selectable)(object)(hasValidQuicksave ? m_continueButton : m_playButton);
			((Selectable)m_quitButton).navigation = navigation;
			if (hasValidQuicksave)
			{
				((UnityEvent)m_continueButton.onClick).AddListener((UnityAction)ContinueFromQuicksaveClicked);
			}
		});
	}

	private void SettingsClicked()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		if (!NetworkingUtilities.EnteringRoom)
		{
			base.pageHandler.TransistionToPage<MainMenuSettingsPage>((PageTransistion)new SetActivePageTransistion());
		}
	}

	private void OnDestroy()
	{
		UserManager.OnSanctionsChanged = (Action)Delegate.Remove(UserManager.OnSanctionsChanged, new Action(HandleSanctions));
	}

	private void PlayClicked()
	{
		StartMultiplayerLobby();
		_ = NetworkingUtilities.EnteringRoom;
	}

	private void ContinueFromQuicksaveClicked()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			Quicksave.ShouldUseSaveData = true;
			if (Quicksave.SavedRun.LobbyType != Quicksave.LobbyMode.Offline)
			{
				StartMultiplayerLobby();
			}
			else
			{
				Quicksave.LoadSavedGameScene();
			}
		}
	}

	private void StartMultiplayerLobby()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (NetworkingUtilities.EnteringRoom)
		{
			return;
		}
		bool shouldShowRestrictedMessageAfterCheck = true;
		if (PhotonNetwork.OfflineMode)
		{
			HandleRestrictedCommunicationModal(m_restrictedCommunicationReason, shouldShowRestrictedMessageAfterCheck);
			return;
		}
		NetworkingUtilities.EnteringRoom = true;
		PlatformManager.CanPlayMultiplayer((Action<RestrictedReason>)((RestrictedReason allowed) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			m_restrictedCommunicationReason = allowed;
			if ((int)allowed != 0)
			{
				HandleRestrictedCommunicationModal(allowed, shouldShowRestrictedMessageAfterCheck);
				NetworkingUtilities.EnteringRoom = false;
			}
			else
			{
				CheckModding();
			}
		}));
	}

	private void HandleRestrictedCommunicationModal(RestrictedReason reason, bool shouldShowParentalControlMessage = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (reason - 2 <= 1)
		{
			if (shouldShowParentalControlMessage)
			{
				ShowParentalControlModal();
			}
		}
		else
		{
			ShowPlayOfflineModal();
		}
	}

	private void CheckModding()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_008d: Expected Obj, but got Unknown
		if (ModUtility.UsingMods)
		{
			string text = LocalizedText.GetText("MODDEDGAME");
			string text2 = LocalizedText.GetText("USINGMODS");
			Option[] array = new Option[2]
			{
				new Option(LocalizedText.GetText("CONTINUE"), (Action)CheckRegion),
				new Option(LocalizedText.GetText("CANCEL"), (Action)(() =>
				{
					NetworkingUtilities.EnteringRoom = false;
				}))
			};
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(text, text2), (ModalContentOption)new ModalButtonsOption(array), (Action)null);
		}
		else
		{
			CheckRegion();
		}
	}

	private void CheckRegion()
	{
		string bestRegion = PhotonUtility.GetBestRegion();
		if (!string.IsNullOrEmpty(bestRegion) && PhotonNetwork.CloudRegion != bestRegion)
		{
			(base.pageHandler.GetPage<MainMenuJoinRoomPage>() as MainMenuJoinRoomPage)?.SwapRegionAuthentication(bestRegion, CreateLobby);
		}
		else
		{
			CreateLobby();
		}
	}

	private void CreateLobby()
	{
		NetCode.Matchmaking.CreateLobby(((EnumSetting<LobbyTypeSetting.LobbyType>)GameHandler.Instance.SettingsHandler.GetSetting<LobbyTypeSetting>()).Value);
	}

	private void JoinClicked()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (NetworkingUtilities.EnteringRoom)
		{
			return;
		}
		bool shouldShowRestrictedMessageAfterCheck = true;
		if (PhotonNetwork.OfflineMode)
		{
			HandleRestrictedCommunicationModal(m_restrictedCommunicationReason, shouldShowRestrictedMessageAfterCheck);
			return;
		}
		PlatformManager.CanPlayMultiplayer((Action<RestrictedReason>)((RestrictedReason allowed) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			m_restrictedCommunicationReason = allowed;
			if ((int)allowed != 0)
			{
				HandleRestrictedCommunicationModal(allowed, shouldShowRestrictedMessageAfterCheck);
			}
			else
			{
				base.pageHandler.TransistionToPage<MainMenuJoinRoomPage>();
			}
		}));
	}

	private void ShowPlayOfflineModal()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_007d: Expected Obj, but got Unknown
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("PLAYOFFLINE"), LocalizedText.GetText("TRYCONNECTAGAIN")), (ModalContentOption)new ModalButtonsOption(new Option[2]
		{
			new Option(LocalizedText.GetText("TRYAGAIN"), (Action)(() =>
			{
				PhotonNetwork.OfflineMode = false;
				NetworkingUtilities.ConnectToNetwork((bool success) =>
				{
					if (!success)
					{
						ShowPlayOfflineModal();
					}
				}, explicitRetry: true);
			})),
			new Option(LocalizedText.GetText("PLAYOFFLINE"), (Action)(() =>
			{
				PhotonNetwork.OfflineMode = true;
			}))
		}), (Action)null);
	}

	private void ShowParentalControlModal()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005e: Expected Obj, but got Unknown
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("PLAYOFFLINE"), LocalizedText.GetText("PARENTAL_CONTROL_INFO")), (ModalContentOption)new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)(() =>
			{
				PhotonNetwork.OfflineMode = true;
			}))
		}), (Action)null);
	}

	private void ConnectToNetwork()
	{
		NetworkingUtilities.ConnectToNetwork((bool success) =>
		{
			if (!success)
			{
				ShowPlayOfflineModal();
			}
		});
	}

	public GameObject GetFirstSelectedGameObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if ((int)m_currenSanction.Action == 2)
		{
			return ((Component)m_quitButton).gameObject;
		}
		if ((int)m_currenSanction.Action == 1)
		{
			return ((Component)m_soloButton).gameObject;
		}
		if (!PhotonNetwork.OfflineMode)
		{
			return ((Component)m_playButton).gameObject;
		}
		return ((Component)m_soloButton).gameObject;
	}
}
