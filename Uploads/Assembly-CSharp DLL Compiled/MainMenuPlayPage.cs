using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.Core;
using Zorro.UI;

public class MainMenuPlayPage : UIPage, IHaveParentPage
{
	[SerializeField]
	private Button m_playButton;

	[SerializeField]
	private TMP_InputField m_usernameField;

	[SerializeField]
	private TMP_InputField m_roomField;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)m_playButton.onClick).AddListener((UnityAction)PlayClicked);
	}

	public (UIPage, PageTransistion) GetParentPage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		return (base.pageHandler.GetPage<MainMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
	}

	public void PlayClicked()
	{
		if (string.IsNullOrEmpty(m_usernameField.text))
		{
			Debug.LogError((object)"Failed to get username field...");
			return;
		}
		if (string.IsNullOrEmpty(m_roomField.text))
		{
			Debug.LogError((object)"Failed to get room name field...");
			return;
		}
		JoinSpecificRoomState joinSpecificRoomState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<JoinSpecificRoomState>(false);
		joinSpecificRoomState.RoomName = m_roomField.text.ToLower();
		joinSpecificRoomState.RegionToJoin = "eu";
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true));
	}
}
