using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using Portningsbolaget.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;
using Zorro.Settings;
using Zorro.UI;
using Zorro.UI.Modal;

public class MainMenuJoinRoomPage : UIPage, IHaveParentPage, INavigationPage, IConnectionCallbacks
{
	public TMP_Text header;

	public TMP_Text info;

	public TMP_InputField roomInput;

	public Button joinButton;

	public Button backButton;

	private bool m_failedRegionSwap;

	private string m_roomCode = string.Empty;

	private PlatformFamily m_targetPlatform;

	private void Awake()
	{
		roomInput.characterLimit = (int)Utilities.ROOM_NAME_LENGTH;
		PhotonNetwork.AddCallbackTarget((object)this);
	}

	private void OnDestroy()
	{
		PhotonNetwork.RemoveCallbackTarget((object)this);
	}

	public override void OnPageEnter()
	{
		((UIPage)this).OnPageEnter();
		if (SetupPage())
		{
			OpenDialog();
		}
	}

	private bool SetupPage()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IPlatform platform = PlatformManager.Platform;
		SteamRuntimeManager val = (SteamRuntimeManager)(object)((platform is SteamRuntimeManager) ? platform : null);
		if (val != null)
		{
			if (!val.UsingBigPictureMode && !val.OnSteamDeck)
			{
				SetupKeyboardMouse();
				return false;
			}
			if ((int)InputHandler.GetCurrentUsedInputScheme() == 0)
			{
				SetupKeyboardMouse();
				return false;
			}
		}
		SetupGamepad();
		return true;
	}

	private void SetupKeyboardMouse()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		((Component)header).gameObject.SetActive(true);
		((Component)info).gameObject.SetActive(true);
		roomInput.onSubmit = new SubmitEvent();
		((UnityEvent<string>)(object)roomInput.onSubmit).AddListener((UnityAction<string>)((string _) =>
		{
			((Selectable)joinButton).Select();
		}));
		((Component)roomInput).gameObject.SetActive(true);
		joinButton.onClick = new ButtonClickedEvent();
		((UnityEvent)joinButton.onClick).AddListener((UnityAction)OnJoinButtonClicked);
		((Component)joinButton).gameObject.SetActive(true);
		backButton.onClick = new ButtonClickedEvent();
		((UnityEvent)backButton.onClick).AddListener((UnityAction)OnBackButtonClicked);
		((Component)backButton).gameObject.SetActive(true);
	}

	private void SetupGamepad()
	{
		((Component)header).gameObject.SetActive(false);
		((Component)info).gameObject.SetActive(false);
		((Component)roomInput).gameObject.SetActive(false);
		((Component)joinButton).gameObject.SetActive(false);
		((Component)backButton).gameObject.SetActive(false);
	}

	private void OnJoinButtonClicked()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			CheckRoomCode(roomInput.text.ToUpper());
		}
		else
		{
			Debug.Log((object)"Ignoring Join Button click because we're still waiting for room join.");
		}
	}

	private void OnBackButtonClicked()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			base.pageHandler.TransistionToPage<MainMenuMainPage>();
		}
		else
		{
			Debug.Log((object)"Ignoring Back Button click because we're still waiting for room join.");
		}
	}

	private void OpenDialog()
	{
		string text = LocalizedText.GetText("JOINGAMESESSION");
		PlatformManager.Platform.OpenDialog(text, (DialogType)2, (Action<string, DialogueResult>)((string room, DialogueResult result) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			if ((int)result == 0)
			{
				Debug.Log((object)("Joining Room: " + room));
				CheckRoomCode(room.ToUpper());
			}
			else if ((int)result == 1)
			{
				Debug.LogError((object)("Failed Joining Room: " + room));
			}
			else if ((int)result == 2)
			{
				OnBackButtonClicked();
			}
		}));
	}

	private void CheckRoomCode(string room)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(room) || room.Length != roomInput.characterLimit)
		{
			string text = LocalizedText.GetText("INVALIDROOMCODE");
			string text2 = LocalizedText.GetText("SHORTROOMCODE");
			text2 = string.Format(text2, roomInput.characterLimit);
			OpenModal(text, text2, room, retryable: true, continuable: false);
			return;
		}
		var (platform, usesMods) = Utilities.CodeToPlatformModState(room[1]);
		PlatformManager.CanCrossPlay(platform, (Action<bool>)((bool allowed) =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (allowed && GameHandler.Instance?.SettingsHandler != null)
			{
				allowed = (int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<CrossPlatformSetting>()).Value != 0 || platform == PlatformUtility.CurrentPlatform;
			}
			if (!allowed)
			{
				string text3 = LocalizedText.GetText("CROSSPLAY");
				string text4 = LocalizedText.GetText("CANTCROSSPLAY");
				OpenModal(text3, text4, room, retryable: false, continuable: false);
			}
			else if (usesMods)
			{
				string text5 = LocalizedText.GetText("MODDEDGAME");
				string text6 = LocalizedText.GetText("MODWARNING");
				OpenModal(text5, text6, room, retryable: false, continuable: true);
			}
			else
			{
				JoinRoom(room);
			}
		}));
	}

	private void OpenModal(string title, string message, string room, bool retryable, bool continuable)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0033: Expected Obj, but got Unknown
		Option[] array = (((int)InputHandler.GetCurrentUsedInputScheme() != 0) ? GetModalOptions(room, retryable, continuable) : GetModalOptions(room, retryable: false, continuable));
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(title, message), (ModalContentOption)new ModalButtonsOption(array), (Action)null);
	}

	private Option[] GetModalOptions(string room, bool retryable, bool continuable)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		if (!retryable)
		{
			if (!continuable)
			{
				return new Option[1]
				{
					new Option(LocalizedText.GetText("OK"), (Action)((Selectable)roomInput).Select)
				};
			}
			return new Option[2]
			{
				new Option(LocalizedText.GetText("CONTINUE"), (Action)(() =>
				{
					JoinRoom(room);
				})),
				new Option(LocalizedText.GetText("CANCEL"), (Action)OnBackButtonClicked)
			};
		}
		return new Option[2]
		{
			new Option(LocalizedText.GetText("TRYAGAIN"), (Action)OpenDialog),
			new Option(LocalizedText.GetText("CANCEL"), (Action)OnBackButtonClicked)
		};
	}

	private void JoinRoom(string room)
	{
		NetworkingUtilities.EnteringRoom = true;
		string text = Utilities.CodeToRegion(room[0]);
		Debug.Log((object)("Got PhotonRoomKey " + room + " And Region " + text + ". Switching Scene..."));
		if (PhotonNetwork.CloudRegion != text && !string.IsNullOrEmpty(text))
		{
			SwapRegionAuthentication(text, () =>
			{
				JoinRoomInternal(room);
			});
		}
		else
		{
			JoinRoomInternal(room);
		}
	}

	public void SwapRegionAuthentication(string regionToAuthenticateIn, Action onSuccess)
	{
		if (GameHandler.TryGetStatus<IsDisconnectingForRegionSwap>(out var _))
		{
			Debug.LogWarning((object)"Attempting to swap authentication when we're already doing that. Doing nothing instead.");
			return;
		}
		PhotonUtility.Authenticate((Action<bool>)((bool authenticated) =>
		{
			if (authenticated)
			{
				SwapToRegion(regionToAuthenticateIn, onSuccess);
			}
			else
			{
				NetworkingUtilities.EnteringRoom = false;
			}
		}));
	}

	private void SwapToRegion(string targetRegion, Action onSuccess)
	{
		IsDisconnectingForRegionSwap regionSwap = new IsDisconnectingForRegionSwap
		{
			TargetRegion = targetRegion,
			PreviousRegion = PhotonNetwork.CloudRegion
		};
		Debug.Log((object)("Changing Region: from " + regionSwap.PreviousRegion + " to " + targetRegion));
		GameHandler.AddStatus<IsDisconnectingForRegionSwap>(regionSwap);
		PhotonNetwork.Disconnect();
		m_failedRegionSwap = false;
		if (!PhotonNetwork.ConnectToRegion(regionSwap.TargetRegion))
		{
			NetworkingUtilities.EnteringRoom = false;
			ShowInvalidRegionModal();
			return;
		}
		PhotonUtility.CoroutineRunner.StartCoroutine(WaitForPhotonState((ClientState)15, () =>
		{
			if (m_failedRegionSwap)
			{
				PhotonNetwork.ConnectToRegion(regionSwap.PreviousRegion);
				NetworkingUtilities.EnteringRoom = false;
				ShowInvalidRegionModal();
			}
			else
			{
				onSuccess?.Invoke();
			}
		}));
	}

	private void ShowInvalidRegionModal()
	{
		string text = LocalizedText.GetText("MODAL_FAILEDPHOTON_TITLE");
		string text2 = LocalizedText.GetText("INVALIDROOMCODE");
		OpenModal(text, text2, string.Empty, retryable: false, continuable: false);
	}

	private void JoinRoomInternal(string room)
	{
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.PhotonDriven, null, JoinRoomAndWaitForSpawn(room));
	}

	private IEnumerator JoinRoomAndWaitForSpawn(string room)
	{
		PhotonUtility.UpdateNickname();
		PhotonNetwork.JoinRoom(room, (string[])null);
		yield return (object)new WaitForSeconds(1f);
		int loopStop = 0;
		while (NetworkingUtilities.EnteringRoom && !PhotonNetwork.IsMessageQueueRunning && loopStop++ < 10000)
		{
			yield return null;
		}
		if (NetworkingUtilities.EnteringRoom)
		{
			yield return LoadingScreenHandler.WaitForCharacterSpawn();
			NetworkingUtilities.EnteringRoom = false;
		}
		else
		{
			Debug.Log((object)"Aborting wait for character spawn because entering the room failed.");
		}
	}

	private IEnumerator WaitForPhotonState(ClientState state, Action callback)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		WaitForSeconds delay = new WaitForSeconds(1f);
		float timeStarted = Time.realtimeSinceStartup;
		yield return delay;
		while (NetworkingUtilities.EnteringRoom && PhotonNetwork.NetworkClientState != state && Time.realtimeSinceStartup - timeStarted < 5f)
		{
			Debug.Log((object)("Waiting for Photon... " + ((object)PhotonNetwork.NetworkClientState/*cast due to constrained. prefix*/).ToString()));
			yield return delay;
		}
		if (PhotonNetwork.NetworkClientState == state)
		{
			callback?.Invoke();
		}
		else
		{
			Debug.LogError((object)$"Timed out waiting to for Photon state: {state}");
			NetworkingUtilities.EnteringRoom = false;
		}
		GameHandler.ClearStatus<IsDisconnectingForRegionSwap>();
	}

	public GameObject GetFirstSelectedGameObject()
	{
		IPlatform platform = PlatformManager.Platform;
		SteamRuntimeManager val = (SteamRuntimeManager)(object)((platform is SteamRuntimeManager) ? platform : null);
		if (val == null || val.UsingBigPictureMode || val.OnSteamDeck)
		{
			return null;
		}
		return ((Component)joinButton).gameObject;
	}

	public (UIPage, PageTransistion) GetParentPage()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		IPlatform platform = PlatformManager.Platform;
		SteamRuntimeManager val = (SteamRuntimeManager)(object)((platform is SteamRuntimeManager) ? platform : null);
		if (val != null)
		{
			val.CloseDialog();
		}
		if ((int)InputHandler.GetCurrentUsedInputScheme() == 1)
		{
			return (base.pageHandler.GetPage<MainMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
		}
		if ((Object)(object)EventSystem.current.currentSelectedGameObject != (Object)(object)((Component)roomInput).gameObject)
		{
			return (base.pageHandler.GetPage<MainMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
		}
		((Selectable)joinButton).Select();
		return ((UIPage)(object)this, (PageTransistion)new SetActivePageTransistion());
	}

	public void OnDisconnected(DisconnectCause cause)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)cause == 15)
		{
			m_failedRegionSwap = true;
		}
	}

	public void OnConnected()
	{
	}

	public void OnConnectedToMaster()
	{
	}

	public void OnRegionListReceived(RegionHandler _)
	{
	}

	public void OnCustomAuthenticationResponse(Dictionary<string, object> _)
	{
	}

	public void OnCustomAuthenticationFailed(string _)
	{
	}
}
