using System.Collections;
using System.Collections.Generic;
using Peak.Network;
using Photon.Pun;
using Portningsbolaget.Photon;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.Core;

public class MainMenu : MonoBehaviour
{
	public const string WILL_DESTROY_QUICKSAVE_KEY = "SAVE_DESTROY_ON_HOST";

	public GameObject credits;

	public Transform mainGuysHolder;

	public const string SceneName = "Title";

	public const string BootSceneName = "Pretitle";

	public Button continueButton;

	public Button joinButton;

	public Button hostButton;

	public Button playSoloButton;

	public Button settingsButton;

	public Button creditsButton;

	public Button quitButton;

	public Button discordButton;

	public Button landfallButton;

	public Button aggrocrabButton;

	private void Start()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		AudioLevels.ResetSliders();
		((UnityEvent)playSoloButton.onClick).AddListener((UnityAction)PlaySoloClicked);
		((UnityEvent)creditsButton.onClick).AddListener((UnityAction)ToggleCredits);
		((Component)quitButton).gameObject.SetActive(true);
		((UnityEvent)quitButton.onClick).AddListener((UnityAction)Quit);
		((UnityEvent)discordButton.onClick).AddListener((UnityAction)OpenDiscord);
		((UnityEvent)landfallButton.onClick).AddListener((UnityAction)OpenLandfallWebsite);
		((UnityEvent)aggrocrabButton.onClick).AddListener((UnityAction)OpenAggrocrabWebsite);
		Time.timeScale = 1f;
		if (NetworkConnector.CurrentConnectionState is KickedState)
		{
			KickedState.DisplayModal();
		}
	}

	public void ToggleCredits()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			credits.SetActive(!credits.activeSelf);
			if (credits.activeSelf)
			{
				RandomizeMainGuys();
			}
		}
	}

	public void OpenDiscord()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			Application.OpenURL("https://discord.gg/peakgame");
		}
	}

	public void OpenLandfallWebsite()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			Application.OpenURL("https://landfall.se/");
		}
	}

	public void OpenAggrocrabWebsite()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			Application.OpenURL("https://aggrocrab.com/");
		}
	}

	public void RandomizeMainGuys()
	{
		Transform val = mainGuysHolder;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < val.childCount; i++)
		{
			list.Add(val.GetChild(i));
		}
		for (int num = list.Count - 1; num > 0; num--)
		{
			int num2 = Random.Range(0, num + 1);
			int index = num;
			List<Transform> list2 = list;
			int index2 = num2;
			Transform val2 = list[num2];
			Transform val3 = list[num];
			Transform val4 = (list[index] = val2);
			val4 = (list2[index2] = val3);
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].SetSiblingIndex(j);
		}
	}

	public void Quit()
	{
		Application.Quit();
	}

	private void PlaySoloClicked()
	{
		if (!NetworkingUtilities.EnteringRoom)
		{
			StartSoloSession();
		}
	}

	private void StartSoloSession()
	{
		NetworkingUtilities.EnteringRoom = true;
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, StartOfflineModeRoutine());
	}

	public static IEnumerator DisconnectForOfflineMode()
	{
		PhotonNetwork.IsMessageQueueRunning = true;
		GameHandler.AddStatus<IsDisconnectingForOfflineMode>(new IsDisconnectingForOfflineMode());
		PhotonNetwork.Disconnect();
		while (PhotonNetwork.IsConnected)
		{
			yield return null;
		}
		PhotonNetwork.OfflineMode = true;
		PhotonUtility.UpdateNickname();
		GameHandler.ClearStatus<IsDisconnectingForOfflineMode>();
	}

	private IEnumerator StartOfflineModeRoutine()
	{
		yield return DisconnectForOfflineMode();
		yield return RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true);
	}
}
