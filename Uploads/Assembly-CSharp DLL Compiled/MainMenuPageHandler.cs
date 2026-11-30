using System;
using System.Collections;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Zorro.Core;
using Zorro.UI;
using Zorro.UI.Modal;

public class MainMenuPageHandler : UIPageHandler
{
	private static readonly int Connected = Animator.StringToHash("Connected");

	public InputActionReference BackReference;

	public Animator IntroAnimation;

	public TextMeshProUGUI ConnectingInfoText;

	private ConnectionState connectionState;

	private bool m_checkingInternet;

	private static bool CanSkipVersionCheck => Debug.isDebugBuild;

	private static Option CloseGameOption
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if (CanSkipVersionCheck)
			{
				return new Option("Nah", (Action)null);
			}
			return new Option(LocalizedText.GetText("OK"), (Action)null);
		}
	}

	private void Awake()
	{
	}

	protected override void Start()
	{
		((UIPageHandler)this).Start();
		connectionState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).CurrentState;
		if (!(connectionState is ChangeRoomState))
		{
			connectionState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<DefaultConnectionState>(false);
		}
		((MonoBehaviour)this).StartCoroutine(AssignCrossplaySettings());
		CloudAPI.CheckVersion((LoginResponse response) =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0098: Expected Obj, but got Unknown
			GameHandler.GetService<NextLevelService>().NewData(response);
			int levelIndex = SingletonAsset<MapBaker>.Instance.GetLevelIndex(response.LevelIndex);
			GameHandler.GetService<MapBundleService>().LoadBundlesNearestIndex(levelIndex);
			if (!response.VersionOkay)
			{
				Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("VERSIONOUTOFDATE"), LocalizedText.GetText("CLOSETHEGAME")), (ModalContentOption)new ModalButtonsOption(new Option[1] { CloseGameOption }), CanSkipVersionCheck ? ((Action)(() =>
				{
				})) : new Action(Application.Quit));
			}
		});
		static IEnumerator AssignCrossplaySettings()
		{
			while (!CloudAPI.CrossplaySettings.IsValid)
			{
				yield return null;
			}
			CloudAPI.CrossplayConfig crossplaySettings = CloudAPI.CrossplaySettings;
			PlatformUtility.SetServerSettings(crossplaySettings.Steam, crossplaySettings.Xbox, crossplaySettings.PlayStation, crossplaySettings.Switch);
		}
	}

	private void Update()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_013f: Expected Obj, but got Unknown
		if (BackReference.action.WasPerformedThisFrame())
		{
			UIPage currentPage = base.currentPage;
			IHaveParentPage val = (IHaveParentPage)(object)((currentPage is IHaveParentPage) ? currentPage : null);
			if (val != null)
			{
				var (val2, val3) = val.GetParentPage();
				((UIPageHandler)this).TransistionToPage(val2, val3);
			}
		}
		if (((int)PhotonNetwork.NetworkClientState == 15 && !(base.currentPage is MainMenuFirstTimeSetupPage)) || PhotonNetwork.OfflineMode)
		{
			IntroAnimation.SetBool(Connected, true);
		}
		if ((!m_checkingInternet && (int)PhotonNetwork.NetworkClientState == 14 && !PhotonNetwork.OfflineMode && !NetworkingUtilities.ConnectingToNetwork && !GameHandler.TryGetStatus<IsDisconnectingForOfflineMode>(out var _) && !GameHandler.TryGetStatus<IsDisconnectingForRegionSwap>(out var _)) || (NetworkingUtilities.FailedToAuth && !m_checkingInternet))
		{
			m_checkingInternet = true;
			Debug.Log((object)"Opening disconnected modal");
			Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("FAILEDTOCONNECT"), LocalizedText.GetText("TRYCONNECTAGAIN")), (ModalContentOption)new ModalButtonsOption(new Option[2]
			{
				new Option(LocalizedText.GetText("TRYAGAIN"), (Action)(() =>
				{
					PhotonNetwork.OfflineMode = false;
					NetworkingUtilities.ConnectToNetwork((bool hasInternet) =>
					{
						m_checkingInternet = false;
					}, explicitRetry: true);
				})),
				new Option(LocalizedText.GetText("PLAYOFFLINE"), (Action)(() =>
				{
					PhotonNetwork.OfflineMode = true;
				}))
			}), (Action)null);
		}
		if (!m_checkingInternet && !NetworkingUtilities.FailedToAuth && connectionState is ChangeRoomState changeRoomState)
		{
			Debug.Log((object)("Changing Room: Region " + changeRoomState.RegionToJoin + " Code " + changeRoomState.RoomName));
			GameHandler.Instance.OnJoinedSession(changeRoomState.RegionToJoin, changeRoomState.RoomName);
			connectionState = null;
		}
		((TMP_Text)ConnectingInfoText).text = GetPrettyStateName();
	}

	private string GetPrettyStateName()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		ClientState networkClientState = PhotonNetwork.NetworkClientState;
		if ((int)networkClientState != 1)
		{
			switch (networkClientState - 12)
			{
			case 0:
			case 4:
			case 5:
				return LocalizedText.GetText("CONNECTING");
			case 3:
				return "";
			default:
				return ((object)networkClientState/*cast due to constrained. prefix*/).ToString();
			}
		}
		return LocalizedText.GetText("AUTHENTICATING");
	}
}
