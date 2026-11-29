using System.Linq;
using TMPro;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zorro.Core;

public class DebugMainMenu : MonoBehaviour
{
	[SerializeField]
	private Button m_matchmakeButton;

	[SerializeField]
	private Button m_debugJoinButton;

	[SerializeField]
	private Button m_debugCreateButton;

	[SerializeField]
	private Button m_debugRejoinButton;

	[SerializeField]
	private TMP_InputField m_usernameField;

	[SerializeField]
	private TMP_InputField m_roomField;

	public bool debugJoinOnAwake = true;

	private static bool first = true;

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
		((UnityEvent)m_matchmakeButton.onClick).AddListener((UnityAction)MatchmakeClicked);
		((UnityEvent)m_debugJoinButton.onClick).AddListener((UnityAction)DebugJoinClicked);
		((UnityEvent)m_debugCreateButton.onClick).AddListener((UnityAction)DebugCreateClicked);
		((UnityEvent)m_debugRejoinButton.onClick).AddListener((UnityAction)DebugRejoinClicked);
		if (debugJoinOnAwake)
		{
			DebugHaxxClicked();
		}
	}

	private void DebugRejoinClicked()
	{
		GameHandler.GetService<ConnectionService>();
		SceneManager.LoadScene("WilIsland");
	}

	private void DebugCreateClicked()
	{
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<HostState>(false).RoomName = "THEPETHEN";
		SceneManager.LoadScene("WilIsland");
	}

	private void DebugJoinClicked()
	{
		((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<JoinSpecificRoomState>(false).RoomName = "THEPETHEN";
		SceneManager.LoadScene("WilIsland");
	}

	private void DebugHaxxClicked()
	{
		ConnectionService service = GameHandler.GetService<ConnectionService>();
		if (CurrentPlayer.Tags.Contains("Client") || !first)
		{
			((StateMachine<ConnectionState>)service.StateMachine).SwitchState<JoinSpecificRoomState>(false).RoomName = "THEPETHEN";
		}
		else
		{
			((StateMachine<ConnectionState>)service.StateMachine).SwitchState<HostState>(false).RoomName = "THEPETHEN";
		}
		first = false;
		SceneManager.LoadScene("WilIsland");
	}

	private void MatchmakeClicked()
	{
		if (!string.IsNullOrEmpty(m_usernameField.text) && !string.IsNullOrEmpty(m_roomField.text))
		{
			JoinSpecificRoomState joinSpecificRoomState = ((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).SwitchState<JoinSpecificRoomState>(false);
			joinSpecificRoomState.RoomName = m_roomField.text.ToLower();
			joinSpecificRoomState.RegionToJoin = "eu";
			SceneManager.LoadScene("WilIsland");
		}
	}
}
