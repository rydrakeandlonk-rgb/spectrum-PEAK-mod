using System;
using Photon.Realtime;
using UnityEngine;

public static class GlobalEvents
{
	public static Action<Item, Character> OnItemRequested;

	public static Action<Item, Character> OnItemConsumed;

	public static Action<RespawnChest, Character> OnRespawnChestOpened;

	public static Action<Luggage, Character> OnLuggageOpened;

	public static Action OnLocalCharacterWonRun;

	public static Action OnSomeoneWonRun;

	public static Action<Character> OnCharacterPassedOut;

	public static Action<Character> OnCharacterDied;

	public static Action<Character, bool> OnCharacterJumped;

	public static Action<Character> OnCharacterLanded;

	public static Action<Character, CharacterAfflictions.STATUSTYPE, bool> OnLocalStatusIncremented;

	public static Action<Character, float> OnCharacterFell;

	public static Action OnRunEnded;

	public static Action<Item> OnBugleTooted;

	public static Action<Character> OnCharacterSpawned;

	public static Action<Character> OnCharacterOwnerDisconnected;

	public static Action OnCharacterAudioLevelsUpdated;

	public static Action<Player> OnPlayerConnected;

	public static Action<Player> OnPlayerDisconnected;

	public static Action<Item> OnItemThrown;

	public static Action<ACHIEVEMENTTYPE> OnAchievementThrown;

	public static Action<bool, Color> OnGemActivated;

	public static Action OnRunSettingsUpdated;

	public static Action<int> OnSoulFreed;

	public static Action<string> OnBeforeSceneLoad;

	public static void ResetAllRunEvents()
	{
		OnItemRequested = null;
		OnItemConsumed = null;
		OnRespawnChestOpened = null;
		OnLuggageOpened = null;
		OnLocalCharacterWonRun = null;
		OnSomeoneWonRun = null;
		OnCharacterPassedOut = null;
		OnCharacterDied = null;
		OnCharacterJumped = null;
		OnCharacterLanded = null;
		OnLocalStatusIncremented = null;
		OnCharacterFell = null;
		OnRunEnded = null;
		OnBugleTooted = null;
		OnCharacterSpawned = null;
		OnCharacterOwnerDisconnected = null;
		OnCharacterAudioLevelsUpdated = null;
		OnPlayerConnected = null;
		OnPlayerDisconnected = null;
		OnItemThrown = null;
		OnAchievementThrown = null;
		OnGemActivated = null;
		OnSoulFreed = null;
	}

	public static void TriggerItemRequested(Item interactor, Character character)
	{
		try
		{
			if (OnItemRequested != null)
			{
				OnItemRequested(interactor, character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerItemConsumed(Item item, Character character)
	{
		try
		{
			if ((Object)(object)item != (Object)null && (Object)(object)character != (Object)null)
			{
				Debug.Log((object)(item.UIData.itemName + " consumed by " + ((Object)((Component)character).gameObject).name));
			}
			if (OnItemConsumed != null)
			{
				OnItemConsumed(item, character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerRespawnChestOpened(RespawnChest chest, Character character)
	{
		try
		{
			if (OnRespawnChestOpened != null)
			{
				OnRespawnChestOpened(chest, character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerLuggageOpened(Luggage luggage, Character character)
	{
		try
		{
			if (OnLuggageOpened != null)
			{
				OnLuggageOpened(luggage, character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerLocalCharacterWonRun()
	{
		try
		{
			if (OnLocalCharacterWonRun != null)
			{
				OnLocalCharacterWonRun();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerSomeoneWonRun()
	{
		try
		{
			if (OnSomeoneWonRun != null)
			{
				OnSomeoneWonRun();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterPassedOut(Character character)
	{
		try
		{
			if (OnCharacterPassedOut != null)
			{
				OnCharacterPassedOut(character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterDied(Character character)
	{
		try
		{
			if (OnCharacterDied != null)
			{
				OnCharacterDied(character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterJumped(Character character, bool doubleJump)
	{
		try
		{
			if (OnCharacterJumped != null)
			{
				OnCharacterJumped(character, doubleJump);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterLanded(Character character)
	{
		try
		{
			if (OnCharacterLanded != null)
			{
				OnCharacterLanded(character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerLocalCharacterStatusIncremented(Character character, CharacterAfflictions.STATUSTYPE statusType, bool changeWasPositive)
	{
		try
		{
			if (OnLocalStatusIncremented != null)
			{
				OnLocalStatusIncremented(character, statusType, changeWasPositive);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterFell(Character character, float time)
	{
		try
		{
			if (OnCharacterFell != null)
			{
				OnCharacterFell(character, time);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerRunEnded()
	{
		try
		{
			if (OnRunEnded != null)
			{
				OnRunEnded();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerBugleTooted(Item bugle)
	{
		try
		{
			if (OnBugleTooted != null)
			{
				OnBugleTooted(bugle);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterSpawned(Character character)
	{
		try
		{
			if (OnCharacterSpawned != null)
			{
				OnCharacterSpawned(character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterDestroyed(Character character)
	{
		try
		{
			if (OnCharacterOwnerDisconnected != null)
			{
				OnCharacterOwnerDisconnected(character);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerCharacterAudioLevelsUpdated()
	{
		try
		{
			if (OnCharacterAudioLevelsUpdated != null)
			{
				OnCharacterAudioLevelsUpdated();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerPlayerConnected(Player player)
	{
		try
		{
			if (OnPlayerConnected != null)
			{
				OnPlayerConnected(player);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerPlayerDisconnected(Player player)
	{
		try
		{
			if (OnPlayerDisconnected != null)
			{
				OnPlayerDisconnected(player);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerItemThrown(Item item)
	{
		try
		{
			item.WasActive();
			if (OnItemThrown != null)
			{
				OnItemThrown(item);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerAchievementThrown(ACHIEVEMENTTYPE cheevo)
	{
		try
		{
			if (OnAchievementThrown != null)
			{
				OnAchievementThrown(cheevo);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerGemActivated(bool activated, Color color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (OnGemActivated != null)
			{
				OnGemActivated(activated, color);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerRunSettingsUpdated()
	{
		try
		{
			if (OnRunSettingsUpdated != null)
			{
				OnRunSettingsUpdated();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerSoulFreed(int phase)
	{
		try
		{
			if (OnSoulFreed != null)
			{
				OnSoulFreed(phase);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void TriggerOnBeforeSceneLoad(string newScene)
	{
		try
		{
			if (OnBeforeSceneLoad != null)
			{
				OnBeforeSceneLoad(newScene);
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}
}
