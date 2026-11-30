using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Peak;
using Photon.Pun;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.InputSystem;
using Zorro.Core;

public class PeakHandler : Singleton<PeakHandler>
{
	public bool summonedHelicopter;

	public GameObject peakSequence;

	public GameObject endCutscene;

	public GameObject endCutsceneFinal;

	public GameObject endCutsceneFinalSpecialDay;

	public GameObject normalSpecialDay;

	public Animator endCutsceneAnimator;

	public float secondsUntilEndscreen = 13f;

	public float secondsUntilEndscreenFinal = 13f;

	public CustomizationRefs firstCutsceneScout;

	public CustomizationRefs[] cutsceneScoutRefs;

	public CustomizationRefs[] finalCutsceneScoutRefs;

	public EndCutsceneScoutHelper[] cutsceneScoutAnims;

	private List<AnimatedMouth> localMouths = new List<AnimatedMouth>();

	public DayNightProfile finalCutsceneDayNightProfile;

	public bool isPlayingCinematic;

	private bool endScreenComplete;

	public bool DEBUG_SHOWALLSCOUTS;

	public GameObject scoutmaster;

	public GameObject[] disableOnEndCutsceneFinal;

	public GameObject[] enableOnEndCutsceneFinal;

	public Animator finalCutsceneAnim;

	public GameObject flareBox;

	public void SummonHelicopter()
	{
		peakSequence.SetActive(true);
		summonedHelicopter = true;
	}

	private void PrepareEndCutscene()
	{
		isPlayingCinematic = true;
		((Component)Singleton<MapHandler>.Instance.segments[3].segmentParent.transform.parent).gameObject.SetActive(true);
		if (Object.op_Implicit((Object)(object)VoidBiome.instance))
		{
			VoidBiome.instance.Deactivate();
		}
		List<Character> allCharacters = Character.AllCharacters;
		foreach (Character item in allCharacters)
		{
			((Component)item.refs.animator).gameObject.SetActive(false);
		}
		((Component)MainCamera.instance).gameObject.SetActive(false);
		MenuWindow.CloseAllWindows();
		peakSequence.SetActive(false);
		((Component)GUIManager.instance.letterboxCanvas).gameObject.SetActive(true);
		((Behaviour)GUIManager.instance.hudCanvas).enabled = false;
		SetCosmetics(allCharacters);
	}

	public void EndCutscene()
	{
		PrepareEndCutscene();
		endCutscene.SetActive(true);
		scoutmaster.SetActive(false);
		((MonoBehaviour)this).StartCoroutine(OpenEndscreen());
	}

	public void EndCutsceneFinal()
	{
		PrepareEndCutscene();
		scoutmaster.SetActive(true);
		endCutsceneFinal.SetActive(true);
		endCutsceneFinalSpecialDay.SetActive(true);
		normalSpecialDay.SetActive(false);
		DayNightManager.instance.BlendProfiles(finalCutsceneDayNightProfile);
		if (Ascents.currentAscent >= 4)
		{
			finalCutsceneAnim.SetBool("HideFlare", true);
			flareBox.SetActive(false);
		}
		else
		{
			finalCutsceneAnim.SetBool("HideFlare", false);
			flareBox.SetActive(true);
		}
		for (int i = 0; i < enableOnEndCutsceneFinal.Length; i++)
		{
			enableOnEndCutsceneFinal[i].SetActive(true);
		}
		for (int j = 0; j < disableOnEndCutsceneFinal.Length; j++)
		{
			disableOnEndCutsceneFinal[j].SetActive(false);
		}
	}

	private IEnumerator OpenEndscreen()
	{
		yield return (object)new WaitForSeconds(secondsUntilEndscreen);
		GUIManager.instance.endScreen.Open();
		while (!endScreenComplete)
		{
			yield return null;
		}
		endCutsceneAnimator.SetBool("Next", true);
		GUIManager.instance.endScreen.Close();
	}

	public void TestEndCutsceneFinal()
	{
		foreach (Character allCharacter in Character.AllCharacters)
		{
			allCharacter.refs.stats.won = true;
		}
		EndCutsceneFinal();
	}

	public void ContinueFinalCutscene()
	{
		endCutsceneFinal.SetActive(false);
		endCutscene.SetActive(true);
		for (int i = 0; i < enableOnEndCutsceneFinal.Length; i++)
		{
			enableOnEndCutsceneFinal[i].SetActive(false);
		}
		for (int j = 0; j < disableOnEndCutsceneFinal.Length; j++)
		{
			disableOnEndCutsceneFinal[j].SetActive(true);
		}
		((MonoBehaviour)this).StartCoroutine(OpenEndscreen());
	}

	private void SetCosmetics(List<Character> characters)
	{
		Singleton<MicrophoneRelay>.Instance.RegisterMicListener((Action<float[]>)OnGetLocalMic);
		characters = characters.Where((Character character) => character.refs.stats.won).ToList();
		characters.Sort((Character c1, Character c2) => ((MonoBehaviourPun)c1).photonView.ViewID.CompareTo(((MonoBehaviourPun)c2).photonView.ViewID));
		SetCosmetic(characters[0], firstCutsceneScout);
		int num = 0;
		for (int num2 = 0; num2 < 4; num2++)
		{
			if (!DEBUG_SHOWALLSCOUTS)
			{
				if (num2 >= characters.Count)
				{
					((Component)cutsceneScoutRefs[num2]).gameObject.SetActive(false);
					continue;
				}
				SetCosmetic(characters[num2], cutsceneScoutRefs[num]);
				num++;
			}
		}
		int num3 = 0;
		for (int num4 = 0; num4 < 4; num4++)
		{
			if (!DEBUG_SHOWALLSCOUTS)
			{
				if (num4 >= characters.Count)
				{
					((Component)finalCutsceneScoutRefs[num4]).gameObject.SetActive(false);
					continue;
				}
				SetCosmetic(characters[num4], finalCutsceneScoutRefs[num3]);
				num3++;
			}
		}
		cutsceneScoutAnims[0].alone = characters.Count <= 1;
		cutsceneScoutAnims[1].alone = characters.Count <= 2;
	}

	private void SetCosmetic(Character character, CustomizationRefs customizationRef)
	{
		character.refs.customization.SetCustomizationForRef(customizationRef);
		if (character.data.isSkeleton)
		{
			customizationRef.SetSkeleton(active: true, isLocal: false);
		}
		BadgeUnlocker.SetBadges(character, customizationRef.sashRenderer);
		AnimatedMouth component = ((Component)customizationRef).GetComponent<AnimatedMouth>();
		AnimatedMouth component2 = ((Component)character).GetComponent<AnimatedMouth>();
		component.audioSource = component2.audioSource;
		component.VoiceHandler = component2.VoiceHandler;
		component.character = component2.character;
		character.refs.voicePositionProvider.SetOverride(((Component)component).transform);
		if (character.IsLocal)
		{
			localMouths.Add(((Component)customizationRef).GetComponent<AnimatedMouth>());
		}
	}

	private void OnGetLocalMic(float[] buffer)
	{
		foreach (AnimatedMouth localMouth in localMouths)
		{
			localMouth.OnGetMic(buffer);
		}
	}

	public void EndScreenComplete()
	{
		Singleton<GameOverHandler>.Instance.ForceEveryPlayerDoneWithEndScreen();
		endScreenComplete = true;
		((MonoBehaviour)this).StartCoroutine(CreditsLogic());
		static IEnumerator CreditsLogic()
		{
			yield return (object)new WaitForSecondsRealtime(20f);
			InputAction anyKeyAction = InputSystem.actions.FindAction("AnyKey", false);
			float timeCreditsStarted = Time.unscaledTime;
			float t = 0f;
			float timeAnyKeyLastPressed = float.NegativeInfinity;
			bool anyKeyPressed = false;
			while (Time.unscaledTime - timeCreditsStarted < 60f)
			{
				if (anyKeyAction != null && anyKeyAction.WasPerformedThisFrame() && !anyKeyPressed)
				{
					anyKeyPressed = true;
					timeAnyKeyLastPressed = Time.unscaledTime;
				}
				if (anyKeyPressed)
				{
					if (GUIManager.TimeLastPaused + 0.5f > timeAnyKeyLastPressed)
					{
						anyKeyPressed = false;
					}
					else if (Time.unscaledTime - timeAnyKeyLastPressed > 0.5f)
					{
						break;
					}
				}
				t += Time.unscaledDeltaTime;
				yield return null;
			}
			Singleton<GameOverHandler>.Instance.LoadAirport();
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (isPlayingCinematic && Object.op_Implicit((Object)(object)Singleton<MicrophoneRelay>.Instance))
		{
			Singleton<MicrophoneRelay>.Instance.UnregisterMicListener((Action<float[]>)OnGetLocalMic);
		}
	}
}
