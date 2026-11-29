using System;
using System.Collections.Generic;
using Peak.Network;
using Peak.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class AudioLevels : MonoBehaviour
{
	private bool _dirty;

	public static Dictionary<string, float> PlayerAudioLevels = new Dictionary<string, float>();

	public List<AudioLevelSlider> sliders;

	[SerializeField]
	private GUIManager guiManager;

	[SerializeField]
	private PauseMenuMainPage mainPage;

	public static void ResetSliders()
	{
		PlayerAudioLevels.Clear();
		GlobalEvents.TriggerCharacterAudioLevelsUpdated();
	}

	public static float GetPlayerLevel(string playerID)
	{
		if (!PlayerAudioLevels.ContainsKey(playerID))
		{
			return 0.5f;
		}
		return PlayerAudioLevels[playerID];
	}

	public static void SetPlayerLevel(string playerID, float f)
	{
		if (!PlayerAudioLevels.ContainsKey(playerID))
		{
			PlayerAudioLevels.Add(playerID, 1f);
		}
		PlayerAudioLevels[playerID] = f;
		GlobalEvents.TriggerCharacterAudioLevelsUpdated();
	}

	private void Update()
	{
		if (_dirty)
		{
			UpdateSliders();
		}
	}

	public void OnEnable()
	{
		if (PhotonNetwork.OfflineMode && Application.isPlaying)
		{
			((Component)((Component)sliders[0]).transform.parent).gameObject.SetActive(false);
			((Behaviour)this).enabled = false;
		}
		_dirty = true;
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(OnPlayerListChanged));
		NetCode.RoomEvents.PlayerLeft += OnPlayerListChanged;
		GUIManager gUIManager = guiManager;
		gUIManager.PauseAction = (Action)Delegate.Combine(gUIManager.PauseAction, new Action(UpdateSliders));
	}

	public void OnDisable()
	{
		NetCode.RoomEvents.PlayerLeft -= OnPlayerListChanged;
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(OnPlayerListChanged));
		GUIManager gUIManager = guiManager;
		gUIManager.PauseAction = (Action)Delegate.Remove(gUIManager.PauseAction, new Action(UpdateSliders));
	}

	private void OnPlayerListChanged(Character _)
	{
		OnPlayerListChanged();
	}

	public void OnPlayerListChanged()
	{
		_dirty = true;
	}

	public void UpdateSliders()
	{
		_dirty = false;
		Player[] playerList = PhotonNetwork.PlayerList;
		int i = 0;
		for (int j = 0; j < playerList.Length; j++)
		{
			if (sliders.Count > j)
			{
				sliders[j].Init(playerList[j]);
			}
			i = j + 1;
		}
		for (; i < sliders.Count; i++)
		{
			sliders[i].Init(null);
		}
		InitNavigation();
	}

	private void InitNavigation()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		Object.op_Implicit((Object)(object)mainPage);
		bool flag = false;
		List<AudioLevelSlider> list = new List<AudioLevelSlider>();
		for (int i = 0; i < sliders.Count; i++)
		{
			AudioLevelSlider audioLevelSlider = sliders[i];
			if (((Behaviour)audioLevelSlider).isActiveAndEnabled && !audioLevelSlider.isLocal)
			{
				list.Add(audioLevelSlider);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			AudioLevelSlider audioLevelSlider2 = list[j];
			bool num = j == list.Count - 1 || !((Component)list[j + 1]).gameObject.activeInHierarchy;
			AudioLevelSlider audioLevelSlider3 = (flag ? list[j - 1] : null);
			SetSliderSelection(next: (num ? null : list[j + 1])?.ParentContainer.MySelectable, current: audioLevelSlider2, prev: audioLevelSlider3?.ParentContainer.MySelectable);
			flag = true;
			if (num)
			{
				Navigation navigation = ((Selectable)mainPage.resumeButton).navigation;
				navigation.mode = (Mode)4;
				navigation.selectOnRight = audioLevelSlider2.ParentContainer.MySelectable;
				((Selectable)mainPage.resumeButton).navigation = navigation;
			}
		}
	}

	private void SetSliderSelection(AudioLevelSlider current, Selectable prev, Selectable next)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Selectable selectOnDown = (Selectable)(((object)next) ?? ((object)mainPage.resumeButton));
		Selectable mySelectable = current.ParentContainer.MySelectable;
		Navigation navigation = default;
		navigation.mode = (Mode)4;
		navigation.selectOnUp = prev;
		navigation.selectOnDown = selectOnDown;
		navigation.selectOnLeft = (Selectable)(object)mainPage.resumeButton;
		navigation.selectOnRight = (Selectable)(object)(NetCode.Session.IsHost ? ((Component)current).GetComponentInChildren<KickButton>().MyButton : null);
		mySelectable.navigation = navigation;
		Slider childSlider = current.ParentContainer.ChildSlider;
		navigation = default;
		navigation.mode = (Mode)4;
		navigation.selectOnUp = prev;
		navigation.selectOnDown = selectOnDown;
		navigation.selectOnLeft = null;
		navigation.selectOnRight = null;
		((Selectable)childSlider).navigation = navigation;
	}
}
