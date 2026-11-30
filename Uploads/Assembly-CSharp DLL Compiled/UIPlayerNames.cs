using System;
using System.Collections;
using Peak.Network;
using Photon.Pun;
using TMPro;
using UnityEngine;
using Zorro.Settings;

public class UIPlayerNames : MonoBehaviour
{
	private int indexCounter;

	public PlayerName[] playerNameText;

	public Sprite[] audioSprites;

	public Sprite mutedAudioSprite;

	public CannibalismSetting localCannibalismSetting;

	public float audioImageTimeoutMax = 1f;

	public static float CANNIBAL_HUNGER_THRESHOLD = 0.7f;

	public void Init(CharacterInteractible characterInteractable, Action<int> callback)
	{
		int idx = ++indexCounter;
		((MonoBehaviour)this).StartCoroutine(GetNameAsync(callback));
		IEnumerator GetNameAsync(Action<int> onComplete)
		{
			string characterGetName = "";
			playerNameText[idx - 1].characterInteractable = characterInteractable;
			while (string.IsNullOrWhiteSpace(characterGetName))
			{
				characterGetName = characterInteractable.GetName();
				yield return null;
			}
			((TMP_Text)playerNameText[idx - 1].text).text = characterGetName;
			for (int i = 0; i < playerNameText.Length; i++)
			{
				((Component)playerNameText[i]).gameObject.SetActive(false);
			}
			localCannibalismSetting = GameHandler.Instance.SettingsHandler.GetSetting<CannibalismSetting>();
			onComplete?.Invoke(idx - 1);
		}
	}

	public void UpdateName(int index, Vector3 position, bool visible, int speakingAmplitude)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)Character.localCharacter) || index >= playerNameText.Length)
		{
			return;
		}
		PlayerName playerName = playerNameText[index];
		if ((Object)(object)playerName == (Object)null)
		{
			return;
		}
		((Component)playerName).transform.position = MainCamera.instance.cam.WorldToScreenPoint(position);
		if (visible)
		{
			if (CanCannibalize(playerName.characterInteractable.character))
			{
				playerName.characterInteractable.character.refs.customization.BecomeChicken();
			}
			((Component)playerName).gameObject.SetActive(true);
			playerName.group.alpha = Mathf.MoveTowards(playerName.group.alpha, 1f, Time.deltaTime * 5f);
			if (Object.op_Implicit((Object)(object)playerName.characterInteractable) && AudioLevels.GetPlayerLevel(playerName.characterInteractable.character.player.GetUserId()) == 0f)
			{
				playerName.audioImage.sprite = mutedAudioSprite;
				return;
			}
			if (speakingAmplitude <= 0)
			{
				playerName.audioImageTimeout -= Time.deltaTime;
				if (playerName.audioImageTimeout <= 0f)
				{
					playerName.audioImage.sprite = audioSprites[0];
				}
			}
			else
			{
				playerName.audioImage.sprite = audioSprites[Mathf.Clamp(speakingAmplitude * 2, 0, audioSprites.Length - 1)];
				playerName.audioImageTimeout = audioImageTimeoutMax;
			}
			if ((Object)(object)playerName.characterInteractable != (Object)null)
			{
				playerName.hostStar.SetActive(((MonoBehaviourPun)playerName.characterInteractable.character).photonView.Owner.IsMasterClient);
			}
		}
		else
		{
			playerName.group.alpha = Mathf.MoveTowards(playerName.group.alpha, 0f, Time.deltaTime * 5f);
			if (playerName.group.alpha < 0.01f && ((Component)playerName).gameObject.activeSelf)
			{
				playerName.characterInteractable.character.refs.customization.BecomeHuman();
				((Component)playerName).gameObject.SetActive(false);
			}
		}
		if ((Character.localCharacter.data.fullyPassedOut || Character.localCharacter.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hunger) < CANNIBAL_HUNGER_THRESHOLD) && ((Component)playerName).gameObject.activeSelf)
		{
			playerName.characterInteractable.character.refs.customization.BecomeHuman();
		}
	}

	private bool CanCannibalize(Character otherCharacter)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if (otherCharacter.isBot)
		{
			return false;
		}
		if (!otherCharacter.refs.customization.isCannibalizable && Character.localCharacter.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hunger) >= CANNIBAL_HUNGER_THRESHOLD && Character.localCharacter.data.fullyConscious && (int)((EnumSetting<OffOnMode>)(object)localCannibalismSetting).Value == 1 && otherCharacter.data.cannibalismPermitted)
		{
			return true;
		}
		return false;
	}

	public void DisableName(int index)
	{
		if (Object.op_Implicit((Object)(object)playerNameText[index]))
		{
			((Component)playerNameText[index]).gameObject.SetActive(false);
		}
	}
}
