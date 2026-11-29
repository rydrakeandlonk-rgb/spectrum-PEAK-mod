using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zorro.Core;
using Zorro.Settings;

public class GUIManager : MonoBehaviour
{
	public delegate void MenuWindowEvent(MenuWindow window);

	public static GUIManager instance;

	public Canvas hudCanvas;

	public Canvas binocularOverlay;

	public Canvas letterboxCanvas;

	public BoardingPass boardingPass;

	public StaminaBar bar;

	public InventoryItemUI[] items;

	public InventoryItemUI backpack;

	public InventoryItemUI temporaryItem;

	public CanvasGroup hudCanvasGroup;

	public CanvasGroup staminaCanvasGroup;

	public CanvasGroup mushroomsCanvasGroup;

	public Sprite emptySprite;

	public UI_Rope ui_rope;

	public GameObject emoteWheel;

	public BackpackWheel backpackWheel;

	public UIPlayerNames playerNames;

	public UI_UseItemProgressFriend friendUseItemProgressPrefab;

	public Transform friendProgressTF;

	public GameObject fogRises;

	public GameObject lavaRises;

	public GameObject gloomRises;

	public GameObject ghostsRise;

	public LoadingScreen loadingScreenPrefab;

	[FormerlySerializedAs("endgameCounter")]
	public EndgameCounter endgame;

	public EndScreen endScreen;

	[SerializeField]
	private GameObject pauseMenu;

	public PauseMenuMainPage pauseMenuMainPage;

	public GameObject muteIcon;

	public List<UI_UseItemProgressFriend> friendUseItemProgressList = new List<UI_UseItemProgressFriend>();

	private TextMeshProUGUI text;

	public GameObject interactName;

	public TextMeshProUGUI interactNameText;

	public GameObject interactPromptPrimary;

	public GameObject interactPromptSecondary;

	public GameObject interactPromptHold;

	public GameObject interactPromptLunge;

	public TextMeshProUGUI interactPromptText;

	public TextMeshProUGUI secondaryInteractPromptText;

	public CanvasGroup strugglePrompt;

	public TextMeshProUGUI itemPromptMain;

	public TextMeshProUGUI itemPromptScroll;

	public TextMeshProUGUI itemPromptSecondary;

	public TextMeshProUGUI itemPromptDrop;

	public TextMeshProUGUI itemPromptThrow;

	public GameObject throwGO;

	public Image throwBar;

	public Gradient throwGradient;

	public GameObject dyingBarObject;

	public RectTransform dyingBarRect;

	public Image dyingBarImage;

	public Gradient dyingBarGradient;

	public Animator dyingBarAnimator;

	public GameObject dyingBarMushrooms;

	public GameObject dyingBarFlag;

	public GameObject spectatingObject;

	public GameObject spectatingInputs;

	public TextMeshProUGUI spectatingNameText;

	public LocalizedText spectatingNameLoc;

	public Color spectatingNameColor;

	public Color spectatingYourselfColor;

	public GameObject heroObject;

	public GameObject heroCanvasObject;

	public Camera heroCamera;

	public Image heroBG;

	public RawImage heroImage;

	public RawImage heroShadowImage;

	public TextMeshProUGUI heroText;

	public TextMeshProUGUI heroDayText;

	public TextMeshProUGUI heroTimeOfDayText;

	public AudioSource stingerSound;

	public Volume blurVolume;

	public Volume coldVolume;

	public Volume sugarRushVolume;

	public ScreenVFX injurySVFX;

	public ScreenVFX coldSVFX;

	public ScreenVFX poisonSVFX;

	public ScreenVFX sugarRushSVFX;

	public ScreenVFX hotSVFX;

	public ScreenVFX energySVFX;

	public ScreenVFX drowsyFX;

	public ScreenVFX heatSVFX;

	public ScreenVFX curseSVFX;

	public ScreenVFX sunscreenSVFX;

	public ScreenVFX thornsSVFX;

	public ScreenVFX sporesSVFX;

	public ScreenVFX sporesWarning;

	public ScreenVFX petrifySVFX;

	public ScreenVFX petrifySVFX2;

	public ScreenVFX petrifySVFXFull;

	public ScreenVFX petrifySVFX2Full;

	public ScreenVFX antiSVFX;

	private Character character;

	public GameObject reticleDefault;

	public GameObject reticleX;

	public GameObject reticleClimb;

	public GameObject reticleClimbJump;

	public GameObject reticleThrow;

	public GameObject reticleReach;

	public GameObject reticleGrasp;

	public GameObject reticleSpike;

	public GameObject reticleRope;

	public GameObject reticleClimbTry;

	public GameObject reticleVine;

	public GameObject reticleBoost;

	public GameObject reticleShoot;

	public GameObject reticleKick;

	public GameObject reticleLadder;

	public Image reticleDefaultImage;

	public Image reticleShootImage;

	public Color reticleColorDefault;

	public Color reticleColorHighlight;

	private Coroutine _heroRoutine;

	public BadgeManager mainBadgeManager;

	public Action PauseAction;

	public GameObject quickSave;

	public bool photosensitivity;

	public bool colorblindness;

	private bool wasPitonClimbing;

	private int lastBlockedInput;

	private bool dead;

	private Character currentSpecCharacter;

	private int ROPE_INVERT = Shader.PropertyToID("Invert");

	private float reticleLock;

	private GameObject lastReticle;

	private List<GameObject> reticleList = new List<GameObject>();

	private Sequence injurySequence;

	private Sequence hungerSequence;

	private Sequence coldSequence;

	private Sequence poisonSequence;

	public int sinceShowedBinocularOverlay = 10;

	private bool canUsePrimaryPrevious;

	private bool canUseSecondaryPrevious;

	public bool wheelActive
	{
		get
		{
			if (!emoteWheel.gameObject.activeSelf)
			{
				return ((Component)backpackWheel).gameObject.activeSelf;
			}
			return true;
		}
	}

	internal IInteractible currentInteractable { get; private set; }

	public ControllerManager controllerManager { get; private set; }

	public static bool InPauseMenu
	{
		get
		{
			GUIManager gUIManager = instance;
			if (gUIManager == null)
			{
				return false;
			}
			return gUIManager.pauseMenu.activeSelf;
		}
	}

	public static float TimeLastPaused { get; private set; }

	public bool windowShowingCursor { get; private set; }

	public bool windowBlockingInput { get; private set; }

	private bool canEmote
	{
		get
		{
			if (!Character.localCharacter.data.dead)
			{
				return !Character.localCharacter.refs.stats.won;
			}
			return false;
		}
	}

	private void Awake()
	{
		instance = this;
		controllerManager = new ControllerManager();
		controllerManager.Init();
		InitReticleList();
	}

	private void OnDestroy()
	{
		controllerManager.Destroy();
		if ((Object)(object)character != (Object)null)
		{
			CharacterItems characterItems = character.refs.items;
			characterItems.onSlotEquipped = (Action)Delegate.Remove(characterItems.onSlotEquipped, new Action(UpdateItemSelections));
			GameUtils gameUtils = GameUtils.instance;
			gameUtils.OnUpdatedFeedData = (Action)Delegate.Remove(gameUtils.OnUpdatedFeedData, new Action(OnUpdatedFeedData));
		}
	}

	private void Start()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		UpdateItemPrompts();
		OnInteractChange();
		throwGO.SetActive(false);
		spectatingObject.SetActive(false);
		heroObject.SetActive(false);
		PhotosensitiveSetting setting = GameHandler.Instance.SettingsHandler.GetSetting<PhotosensitiveSetting>();
		ColorblindSetting setting2 = GameHandler.Instance.SettingsHandler.GetSetting<ColorblindSetting>();
		photosensitivity = (int)((EnumSetting<OffOnMode>)(object)setting).Value == 1;
		colorblindness = (int)((EnumSetting<OffOnMode>)(object)setting2).Value == 1;
		NicksUIFix();
	}

	private void NicksUIFix()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = default;
		if (((Component)muteIcon.transform.GetChild(0)).TryGetComponent<RectTransform>(ref val))
		{
			val.sizeDelta = Vector2.op_Implicit(new Vector3(163f, 30f));
		}
		TextMeshProUGUI val2 = default;
		if (((Component)muteIcon.transform.GetChild(0)).TryGetComponent<TextMeshProUGUI>(ref val2))
		{
			((TMP_Text)val2).fontSizeMin = 12f;
			((TMP_Text)val2).fontSizeMax = 26f;
			((TMP_Text)val2).font = ((TMP_Text)interactNameText).font;
		}
		Transform val3 = TransformExtensions.FindChildRecursive(((Component)this).transform, "ControllerPrompts");
		if ((Object)(object)val3 == (Object)null)
		{
			val3 = TransformExtensions.FindChildRecursive(((Component)this).transform, "Controller-Prompts");
		}
		if ((Object)(object)val3 != (Object)null)
		{
			((Component)val3).GetComponent<RectTransform>().anchoredPosition = new Vector2(-320.02f, 38.3f);
			((Component)val3).GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 100f);
			val3.localScale = Vector3.one * 0.95f;
		}
	}

	private void LateUpdate()
	{
		UpdateBinocularOverlay();
		UpdateWindowStatus();
		if (Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			if (Interaction.instance.currentHovered != currentInteractable)
			{
				OnInteractChange();
			}
			if (wasPitonClimbing)
			{
				RefreshInteractablePrompt();
			}
			interactPromptLunge.SetActive(Character.localCharacter.data.isClimbing && Character.localCharacter.data.currentStamina < 0.05f && Character.localCharacter.data.currentStamina > 0.0001f);
			wasPitonClimbing = Character.localCharacter.data.climbingSpikeCount > 0 && Character.localCharacter.data.isClimbing;
			if (!Object.op_Implicit((Object)(object)character))
			{
				character = Character.localCharacter;
				CharacterItems characterItems = character.refs.items;
				characterItems.onSlotEquipped = (Action)Delegate.Combine(characterItems.onSlotEquipped, new Action(UpdateItemSelections));
				GameUtils gameUtils = GameUtils.instance;
				gameUtils.OnUpdatedFeedData = (Action)Delegate.Combine(gameUtils.OnUpdatedFeedData, new Action(OnUpdatedFeedData));
			}
			muteIcon.SetActive(!Character.localCharacter.refs.voice.transmitting && !PhotonNetwork.OfflineMode);
			UpdateReticle();
			UpdateThrow();
			UpdateRope();
			UpdateDyingBar();
			UpdateEmoteWheel();
			TestUpdateItemPrompts();
			UpdateSpectate();
			UpdatePaused();
		}
		UpdateItems();
	}

	public void UpdateWindowStatus()
	{
		windowShowingCursor = false;
		windowBlockingInput = false;
		foreach (MenuWindow allActiveWindow in MenuWindow.AllActiveWindows)
		{
			if (allActiveWindow.blocksPlayerInput)
			{
				lastBlockedInput = Time.frameCount;
			}
			if (allActiveWindow.showCursorWhileOpen)
			{
				windowShowingCursor = true;
			}
		}
		if (pauseMenu.activeSelf)
		{
			windowShowingCursor = true;
			windowBlockingInput = true;
		}
		if (Time.frameCount < lastBlockedInput + 2)
		{
			windowBlockingInput = true;
		}
	}

	public void UpdatePaused()
	{
		if (Character.localCharacter.input.pauseWasPressed && !LoadingScreenHandler.loading && !pauseMenu.activeSelf)
		{
			if (wheelActive || endScreen.isOpen)
			{
				return;
			}
			pauseMenu.SetActive(true);
			PauseAction?.Invoke();
			Character.localCharacter.input.pauseWasPressed = false;
		}
		if (InPauseMenu)
		{
			TimeLastPaused = Time.unscaledTime;
		}
	}

	private void UpdateItemSelections()
	{
		for (int i = 0; i < items.Length; i++)
		{
			if (i < Character.observedCharacter.player.itemSlots.Length)
			{
				items[i].SetSelected();
			}
		}
		backpack.SetSelected();
	}

	private void OnUpdatedFeedData()
	{
		List<FeedData> feedData = GameUtils.instance.GetFeedDataForReceiver(((MonoBehaviourPun)Character.localCharacter).photonView.ViewID);
		int i;
		for (i = 0; i < feedData.Count; i++)
		{
			if (!friendUseItemProgressList.Any((UI_UseItemProgressFriend f) => f.giverID == feedData[i].giverID))
			{
				UI_UseItemProgressFriend uI_UseItemProgressFriend = Object.Instantiate<UI_UseItemProgressFriend>(friendUseItemProgressPrefab, friendProgressTF);
				friendUseItemProgressList.Add(uI_UseItemProgressFriend);
				uI_UseItemProgressFriend.Init(feedData[i]);
			}
		}
		int i2;
		for (i2 = 0; i2 < friendUseItemProgressList.Count; i2++)
		{
			if (!feedData.Any((FeedData f) => f.giverID == friendUseItemProgressList[i2].giverID))
			{
				friendUseItemProgressList[i2].Kill();
				friendUseItemProgressList.RemoveAt(i2);
			}
		}
	}

	public void ForcePlayStinger(AudioClip stinger)
	{
		stingerSound.Stop();
		if ((Object)(object)stinger != (Object)null)
		{
			stingerSound.clip = stinger;
			stingerSound.Play();
		}
	}

	public void SetHeroTitle(string text, AudioClip stinger, bool mysteryTime = false)
	{
		if (_heroRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(_heroRoutine);
		}
		if (Object.op_Implicit((Object)(object)stingerSound) && (Object)(object)stinger != (Object)null)
		{
			stingerSound.clip = stinger;
			stingerSound.Play();
		}
		_heroRoutine = ((MonoBehaviour)this).StartCoroutine(HeroRoutine(text));
		IEnumerator HeroRoutine(string heroString)
		{
			heroCanvasObject.gameObject.SetActive(true);
			yield return null;
			string dayString = DayNightManager.instance.DayCountString();
			string timeOfDayString = DayNightManager.instance.TimeOfDayString();
			if (mysteryTime)
			{
				dayString = LocalizedText.GetText("DAY").Replace("#", "???");
			}
			heroObject.gameObject.SetActive(true);
			((Graphic)heroImage).color = new Color(((Graphic)heroImage).color.r, ((Graphic)heroImage).color.g, ((Graphic)heroImage).color.b, 1f);
			((Graphic)heroShadowImage).color = new Color(((Graphic)heroShadowImage).color.r, ((Graphic)heroShadowImage).color.g, ((Graphic)heroShadowImage).color.b, 0.12f);
			((TMP_Text)heroDayText).text = "";
			((TMP_Text)heroTimeOfDayText).text = "";
			((Graphic)heroBG).color = new Color(0f, 0f, 0f, 0f);
			DOTweenModuleUI.DOFade(heroBG, 0.5f, 0.5f);
			for (int i = 0; i < heroString.Length; i++)
			{
				((TMP_Text)heroText).text = heroString.Substring(0, i + 1);
				heroCamera.Render();
				yield return (object)new WaitForSeconds(0.1f);
			}
			yield return (object)new WaitForSeconds(0.5f);
			for (int i = 0; i < dayString.Length; i++)
			{
				((TMP_Text)heroDayText).text = dayString.Substring(0, i + 1);
				heroCamera.Render();
				yield return (object)new WaitForSeconds(0.066f);
			}
			yield return (object)new WaitForSeconds(0.5f);
			if (!mysteryTime)
			{
				for (int i = 0; i < timeOfDayString.Length; i++)
				{
					((TMP_Text)heroTimeOfDayText).text = timeOfDayString.Substring(0, i + 1);
					heroCamera.Render();
					yield return (object)new WaitForSeconds(0.066f);
				}
			}
			yield return (object)new WaitForSeconds(1.5f);
			DOTweenModuleUI.DOFade((Graphic)(object)heroImage, 0f, 2f);
			DOTweenModuleUI.DOFade((Graphic)(object)heroShadowImage, 0f, 1f);
			DOTweenModuleUI.DOFade(heroBG, 0f, 2f);
			yield return (object)new WaitForSeconds(2f);
			heroObject.gameObject.SetActive(false);
			heroCanvasObject.gameObject.SetActive(false);
		}
	}

	public void OpenBackpackWheel(BackpackReference backpackReference, int slotCount, BackpackSlot.BackpackType backpackType)
	{
		if (!wheelActive && !windowBlockingInput)
		{
			Character.localCharacter.data.usingBackpackWheel = true;
			backpackWheel.InitWheel(backpackReference, slotCount, backpackType);
		}
	}

	public void CloseBackpackWheel()
	{
		Character.localCharacter.data.usingBackpackWheel = false;
		((Component)backpackWheel).gameObject.SetActive(false);
	}

	private void UpdateEmoteWheel()
	{
		if (canEmote && Character.localCharacter.input.emoteIsPressed && !Character.localCharacter.data.isClimbing)
		{
			if (!wheelActive && !windowBlockingInput)
			{
				emoteWheel.SetActive(true);
				Character.localCharacter.data.usingEmoteWheel = true;
			}
		}
		else if (Character.localCharacter.data.usingEmoteWheel)
		{
			emoteWheel.SetActive(false);
			Character.localCharacter.data.usingEmoteWheel = false;
		}
	}

	private void UpdateDyingBar()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		dyingBarObject.gameObject.SetActive(Character.localCharacter.data.fullyPassedOut || Character.localCharacter.data.dead);
		if (dyingBarObject.gameObject.activeSelf)
		{
			dyingBarImage.fillAmount = 1f - Character.localCharacter.data.deathTimer;
			((Graphic)dyingBarImage).color = dyingBarGradient.Evaluate(1f - Character.localCharacter.data.deathTimer);
			dyingBarMushrooms.SetActive(Character.localCharacter.refs.afflictions.willZombify);
			dyingBarFlag.SetActive(Character.localCharacter.data.checkpointFlags.Count > 0);
			if (Character.localCharacter.data.deathTimer >= 1f && !dead)
			{
				dyingBarAnimator.Play("Dead", 0, 0f);
				dead = true;
			}
		}
		else
		{
			dead = false;
		}
	}

	private void UpdateSpectate()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)MainCameraMovement.specCharacter != (Object)(object)currentSpecCharacter))
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)currentSpecCharacter) && (Object)(object)currentSpecCharacter != (Object)(object)Character.localCharacter)
		{
			CharacterItems characterItems = currentSpecCharacter.refs.items;
			characterItems.onSlotEquipped = (Action)Delegate.Remove(characterItems.onSlotEquipped, new Action(UpdateItemSelections));
		}
		currentSpecCharacter = MainCameraMovement.specCharacter;
		if (Object.op_Implicit((Object)(object)currentSpecCharacter))
		{
			spectatingObject.SetActive(true);
			spectatingInputs.SetActive(Character.localCharacter.data.dead);
			if ((Object)(object)currentSpecCharacter == (Object)(object)Character.localCharacter)
			{
				spectatingNameLoc.autoSet = true;
				spectatingNameLoc.SetIndex("YOURSELF");
				((Graphic)spectatingNameText).color = spectatingYourselfColor;
				return;
			}
			CharacterItems characterItems2 = currentSpecCharacter.refs.items;
			characterItems2.onSlotEquipped = (Action)Delegate.Combine(characterItems2.onSlotEquipped, new Action(UpdateItemSelections));
			UpdateItemSelections();
			spectatingNameLoc.autoSet = false;
			((TMP_Text)spectatingNameText).text = MainCameraMovement.specCharacter.characterName;
			((Graphic)spectatingNameText).color = spectatingNameColor;
		}
		else
		{
			spectatingObject.SetActive(false);
		}
	}

	private void UpdateRope()
	{
		RopeSpool ropeSpool = default;
		if (Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem) && ((Component)Character.localCharacter.data.currentItem).TryGetComponent<RopeSpool>(ref ropeSpool))
		{
			((Component)ui_rope).gameObject.SetActive(true);
			if (Object.op_Implicit((Object)(object)ropeSpool.rope))
			{
				ui_rope.UpdateRope(ropeSpool.rope.GetRopeSegments().Count);
			}
			Shader.SetGlobalFloat(ROPE_INVERT, (float)(ropeSpool.isAntiRope ? 1 : 0));
		}
		else
		{
			((Component)ui_rope).gameObject.SetActive(false);
		}
	}

	private void UpdateWebs()
	{
	}

	private void UpdateThrow()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		throwGO.SetActive(Character.localCharacter.refs.items.throwChargeLevel > 0f);
		if (Character.localCharacter.refs.items.throwChargeLevel > 0f)
		{
			float fillAmount = Mathf.Lerp(0.692f, 0.808f, Character.localCharacter.refs.items.throwChargeLevel);
			throwBar.fillAmount = fillAmount;
			((Graphic)throwBar).color = throwGradient.Evaluate(Character.localCharacter.refs.items.throwChargeLevel);
		}
	}

	private void UpdateReticle()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)reticleDefaultImage).color = ((character.data.sinceCanClimb < 0.05f) ? reticleColorHighlight : reticleColorDefault);
		if (Character.localCharacter.data.fullyPassedOut || Character.localCharacter.data.dead)
		{
			SetReticle(null);
		}
		else if (reticleLock > 0f)
		{
			reticleLock -= Time.deltaTime;
		}
		else if ((Object)(object)Character.localCharacter.data.currentClimbHandle != (Object)null)
		{
			SetReticle(reticleSpike);
		}
		else if (Character.localCharacter.data.isRopeClimbing)
		{
			SetReticle(reticleRope);
		}
		else if (Character.localCharacter.data.sincePalJump < 0.5f)
		{
			SetReticle(reticleBoost);
		}
		else if (Character.localCharacter.refs.items.throwChargeLevel > 0f)
		{
			SetReticle(reticleThrow);
		}
		else if (Character.localCharacter.data.sincePressClimb < 0.1f && Character.localCharacter.refs.climbing.CanClimb())
		{
			SetReticle(reticleClimbTry);
		}
		else if (Character.localCharacter.data.isClimbing)
		{
			if (Character.localCharacter.OutOfStamina())
			{
				SetReticle(reticleX);
			}
			else if (Object.op_Implicit((Object)(object)character.data.climbMod) && character.data.climbMod.staminaUsageMultiplier <= 0.34f)
			{
				SetReticle(reticleLadder);
			}
			else
			{
				SetReticle(reticleClimb);
			}
		}
		else if (Character.localCharacter.data.isReaching)
		{
			SetReticle(reticleReach);
		}
		else if (Character.localCharacter.data.isVineClimbing)
		{
			SetReticle(reticleVine);
		}
		else if (Character.localCharacter.data.isKicking)
		{
			SetReticle(reticleKick);
		}
		else if (Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem) && Character.localCharacter.data.currentItem.UIData.isShootable && Character.localCharacter.data.currentItem.CanUsePrimary())
		{
			SetReticle(reticleShoot);
			if (Character.localCharacter.data.currentItem.raycastingCharacter)
			{
				((Graphic)reticleShootImage).color = reticleColorHighlight;
			}
			else
			{
				((Graphic)reticleShootImage).color = reticleColorDefault;
			}
		}
		else if (!emoteWheel.gameObject.activeSelf)
		{
			SetReticle(reticleDefault);
		}
		else
		{
			SetReticle(null);
		}
	}

	public void ReticleLand()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		RectTransform component = reticleDefault.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(40f, 10f);
		TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(component, new Vector2(10f, 10f), 0.33f, false), (Ease)10);
	}

	public void Grasp()
	{
		if ((Object)(object)lastReticle != (Object)(object)reticleGrasp)
		{
			SetReticle(reticleGrasp);
			reticleGrasp.GetComponent<Animator>().Play("Play", 0, 0f);
			reticleLock = 1f;
		}
	}

	public void ClimbJump()
	{
		SetReticle(reticleClimbJump);
		reticleLock = 0.5f;
	}

	private void SetReticle(GameObject activeReticle)
	{
		if ((Object)(object)activeReticle == (Object)(object)lastReticle && (Object)(object)activeReticle != (Object)null)
		{
			return;
		}
		lastReticle = activeReticle;
		for (int i = 0; i < reticleList.Count; i++)
		{
			if ((Object)(object)reticleList[i] != (Object)(object)activeReticle)
			{
				reticleList[i].SetActive(false);
			}
		}
		if (Object.op_Implicit((Object)(object)activeReticle))
		{
			activeReticle.SetActive(true);
		}
	}

	private void InitReticleList()
	{
		reticleList.Add(reticleDefault);
		reticleList.Add(reticleRope);
		reticleList.Add(reticleSpike);
		reticleList.Add(reticleThrow);
		reticleList.Add(reticleReach);
		reticleList.Add(reticleX);
		reticleList.Add(reticleClimb);
		reticleList.Add(reticleClimbJump);
		reticleList.Add(reticleClimbTry);
		reticleList.Add(reticleGrasp);
		reticleList.Add(reticleVine);
		reticleList.Add(reticleBoost);
		reticleList.Add(reticleShoot);
		reticleList.Add(reticleKick);
		reticleList.Add(reticleLadder);
	}

	private void UpdateDebug()
	{
	}

	private IEnumerator ScreenshotRoutine(bool disableHud)
	{
		bool cacheEnabled = ((Behaviour)hudCanvas).enabled;
		if (disableHud)
		{
			((Behaviour)hudCanvas).enabled = false;
		}
		yield return null;
		string text = "";
		if (Application.isEditor)
		{
			text = "Screenshots/";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}
		string path = "Screenshot_" + DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss") + ".png";
		ScreenCapture.CaptureScreenshot(Path.Combine(text, path), 2);
		yield return null;
		((Behaviour)hudCanvas).enabled = cacheEnabled;
	}

	public void AddStatusFX(CharacterAfflictions.STATUSTYPE type, float amount)
	{
		switch (type)
		{
		case CharacterAfflictions.STATUSTYPE.Injury:
			InjuryFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Drowsy:
			DrowsyFX();
			break;
		case CharacterAfflictions.STATUSTYPE.Hunger:
			HungerFX();
			break;
		case CharacterAfflictions.STATUSTYPE.Poison:
			PoisonFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Thorns:
			ThornsFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Cold:
			ColdFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Hot:
			HotFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Curse:
			CurseFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Spores:
			SporesFX(1f);
			break;
		default:
			InjuryFX(amount);
			break;
		case CharacterAfflictions.STATUSTYPE.Web:
		case CharacterAfflictions.STATUSTYPE.FlyTrap:
			break;
		}
	}

	private void InjuryFX(float amount)
	{
		GamefeelHandler.instance.AddPerlinShake((amount + 1f) * 5f, 0.3f);
		injurySVFX.Play(amount);
	}

	private void CurseFX(float amount)
	{
		GamefeelHandler.instance.AddPerlinShake((amount + 1f) * 30f, 0.3f);
		curseSVFX.Play(amount);
	}

	private void HungerFX()
	{
	}

	private void DrowsyFX()
	{
		float num = 1f;
		GamefeelHandler.instance.AddPerlinShake(num * 5f, 0.3f);
		drowsyFX.Play(num);
	}

	private void PoisonFX(float amount)
	{
		amount = 0.5f;
		GamefeelHandler.instance.AddPerlinShake(amount * 5f, 0.3f);
		poisonSVFX.Play(amount);
	}

	private void ThornsFX(float amount)
	{
		amount = 0.5f;
		GamefeelHandler.instance.AddPerlinShake(amount * 5f, 0.3f);
		thornsSVFX.Play(amount);
	}

	private void SporesFX(float amount)
	{
		GamefeelHandler.instance.AddPerlinShake(amount * 5f, 0.3f);
		sporesSVFX.Play(amount);
	}

	public void PlayPertrifyFX(float amount)
	{
		GamefeelHandler.instance.AddPerlinShake(amount * 10f, 0.3f);
		float amount2 = amount * 0.9f + 0.1f;
		petrifySVFX.Play(amount2, actuallyUseAmount: true);
		petrifySVFX2.Play(amount2, actuallyUseAmount: true);
	}

	public void PlayPertrifyFullFX()
	{
		petrifySVFXFull.Play(1f, actuallyUseAmount: true);
		petrifySVFX2Full.Play(1f, actuallyUseAmount: true);
	}

	private void ColdFX(float amount)
	{
		amount = 1f;
		GamefeelHandler.instance.AddPerlinShake(amount * 2f, 1f, 30f);
		PlayFXSequence(ref coldSequence, coldVolume, amount);
	}

	private void HotFX(float amount)
	{
		amount = 1f;
		GamefeelHandler.instance.AddPerlinShake(amount * 2f, 1f, 30f);
		hotSVFX.Play(amount);
	}

	private void PlayFXSequence(ref Sequence sequence, Volume volume, float amount)
	{
		TweenExtensions.Kill((Tween)(object)sequence, false);
		sequence = DOTween.Sequence();
		TweenSettingsExtensions.Append(sequence, (Tween)(object)DOTween.To((DOGetter<float>)(() => volume.weight), (DOSetter<float>)((float x) =>
		{
			volume.weight = x;
		}), amount, photosensitivity ? 0.12f : 0.06f));
		TweenSettingsExtensions.AppendInterval(sequence, 0.25f * amount);
		TweenSettingsExtensions.Append(sequence, (Tween)(object)DOTween.To((DOGetter<float>)(() => volume.weight), (DOSetter<float>)((float x) =>
		{
			volume.weight = x;
		}), 0f, 0.45f));
	}

	public void StartSugarRush()
	{
		float num = 1f;
		if (instance.photosensitivity)
		{
			num = 0.25f;
		}
		DOTween.To((DOGetter<float>)(() => sugarRushVolume.weight), (DOSetter<float>)((float x) =>
		{
			sugarRushVolume.weight = x;
		}), num, 0.5f);
		instance.bar.AddRainbow();
	}

	public void EndSugarRush()
	{
		DOTween.To((DOGetter<float>)(() => sugarRushVolume.weight), (DOSetter<float>)((float x) =>
		{
			sugarRushVolume.weight = x;
		}), 0f, 0.5f);
		instance.bar.RemoveRainbow();
	}

	public void StartEnergyDrink()
	{
		energySVFX.StartFX(0.15f);
	}

	public void EndEnergyDrink()
	{
		energySVFX.EndFX();
	}

	private void HeatFX(float amount)
	{
		amount = 1f;
		heatSVFX.Play(amount);
	}

	public void StartHeat()
	{
		heatSVFX.StartFX();
	}

	public void EndHeat()
	{
		heatSVFX.EndFX();
	}

	public void StartSunscreen()
	{
		sunscreenSVFX.StartFX();
	}

	public void EndSunscreen()
	{
		sunscreenSVFX.EndFX();
	}

	public void StartAnti()
	{
		antiSVFX.StartFX(1f);
	}

	public void EndAnti()
	{
		antiSVFX.EndFX();
	}

	private void OnInteractChange()
	{
		if (ClassExtensionsMethods.UnityObjectExists<IInteractible>(currentInteractable))
		{
			currentInteractable.HoverExit();
		}
		currentInteractable = Interaction.instance.currentHovered;
		if (ClassExtensionsMethods.UnityObjectExists<IInteractible>(currentInteractable))
		{
			currentInteractable.HoverEnter();
		}
		RefreshInteractablePrompt();
	}

	public void RefreshInteractablePrompt()
	{
		if (ClassExtensionsMethods.UnityObjectExists<IInteractible>(currentInteractable))
		{
			((TMP_Text)interactPromptText).text = currentInteractable.GetInteractionText();
			interactName.SetActive(true);
			interactPromptPrimary.SetActive(true);
			interactPromptSecondary.SetActive(false);
			interactPromptHold.SetActive(false);
			if (currentInteractable is Item)
			{
				((TMP_Text)interactNameText).text = ((Item)currentInteractable).GetItemName();
			}
			else if (currentInteractable is CharacterInteractible characterInteractible)
			{
				interactPromptPrimary.SetActive(characterInteractible.IsPrimaryInteractible(Character.localCharacter));
				interactName.SetActive(false);
				if (characterInteractible.IsSecondaryInteractible(Character.localCharacter))
				{
					interactPromptSecondary.SetActive(true);
					((TMP_Text)secondaryInteractPromptText).text = characterInteractible.GetSecondaryInteractionText();
				}
			}
			else
			{
				((TMP_Text)interactNameText).text = currentInteractable.GetName();
			}
		}
		else
		{
			interactName.SetActive(false);
			interactPromptPrimary.SetActive(false);
			interactPromptSecondary.SetActive(false);
			interactPromptHold.SetActive(false);
		}
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && Character.localCharacter.data.climbingSpikeCount > 0 && Character.localCharacter.data.isClimbing)
		{
			interactPromptSecondary.SetActive(true);
			((TMP_Text)secondaryInteractPromptText).text = LocalizedText.GetText("SETPITON");
		}
	}

	public void EnableBinocularOverlay()
	{
		sinceShowedBinocularOverlay = 0;
	}

	private void UpdateBinocularOverlay()
	{
		if (sinceShowedBinocularOverlay > 1)
		{
			((Behaviour)binocularOverlay).enabled = false;
		}
		else
		{
			((Behaviour)binocularOverlay).enabled = true;
		}
		sinceShowedBinocularOverlay++;
	}

	public void BlurBinoculars()
	{
	}

	public void UpdateItems()
	{
		if ((Object)(object)Character.observedCharacter == (Object)null)
		{
			return;
		}
		if ((Object)(object)Character.observedCharacter.player == (Object)null)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i].SetItem(null);
			}
			backpack.SetItem(null);
			UpdateItemPrompts();
			((Component)temporaryItem).gameObject.SetActive(false);
			return;
		}
		for (int j = 0; j < items.Length; j++)
		{
			if (j < Character.observedCharacter.player.itemSlots.Length)
			{
				items[j].SetItem(Character.observedCharacter.player.itemSlots[j]);
			}
		}
		backpack.SetItem(Character.observedCharacter.player.backpackSlot);
		if (!Character.observedCharacter.player.GetItemSlot(250).IsEmpty())
		{
			((Component)temporaryItem).gameObject.SetActive(true);
			temporaryItem.SetItem(Character.observedCharacter.player.GetItemSlot(250));
		}
		else
		{
			((Component)temporaryItem).gameObject.SetActive(false);
			temporaryItem.Clear();
		}
		UpdateItemPrompts();
		bar.ChangeBar();
	}

	public void PlayDayNightText(int x)
	{
	}

	private void TestUpdateItemPrompts()
	{
		if (!Object.op_Implicit((Object)(object)Character.localCharacter) || !Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
		{
			canUsePrimaryPrevious = false;
			canUseSecondaryPrevious = false;
			return;
		}
		bool flag = Character.localCharacter.data.currentItem.CanUsePrimary();
		bool flag2 = Character.localCharacter.data.currentItem.CanUseSecondary();
		if (flag != canUsePrimaryPrevious || flag2 != canUseSecondaryPrevious)
		{
			UpdateItemPrompts();
		}
		canUsePrimaryPrevious = flag;
		canUsePrimaryPrevious = flag2;
	}

	public void UpdateItemPrompts()
	{
		if ((Object)(object)Character.localCharacter != (Object)null && (Object)(object)Character.localCharacter == (Object)(object)Character.observedCharacter && Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem))
		{
			Item currentItem = Character.localCharacter.data.currentItem;
			Item.ItemUIData uIData = currentItem.UIData;
			((TMP_Text)itemPromptMain).text = GetMainInteractPrompt(currentItem);
			((TMP_Text)itemPromptSecondary).text = GetSecondaryInteractPrompt(currentItem);
			((TMP_Text)itemPromptScroll).text = LocalizedText.GetText(uIData.scrollInteractPrompt);
			((Component)itemPromptMain).gameObject.SetActive(uIData.hasMainInteract && Character.localCharacter.data.currentItem.CanUsePrimary());
			((Component)itemPromptSecondary).gameObject.SetActive(uIData.hasSecondInteract && !uIData.hideSecondInteract && Character.localCharacter.data.currentItem.CanUseSecondary());
			((Component)itemPromptScroll).gameObject.SetActive(uIData.hasScrollingInteract);
			((Component)itemPromptDrop).gameObject.SetActive(uIData.canDrop);
			((Component)itemPromptThrow).gameObject.SetActive(uIData.canThrow);
		}
		else
		{
			((Component)itemPromptMain).gameObject.SetActive(false);
			((Component)itemPromptSecondary).gameObject.SetActive(false);
			((Component)itemPromptScroll).gameObject.SetActive(false);
			((Component)itemPromptDrop).gameObject.SetActive(false);
			((Component)itemPromptThrow).gameObject.SetActive(false);
		}
	}

	public void TheFogRises()
	{
		fogRises.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(FogRisesRoutine());
		IEnumerator FogRisesRoutine()
		{
			yield return (object)new WaitForSeconds(4f);
			fogRises.SetActive(false);
		}
	}

	public void TheLavaRises()
	{
		lavaRises.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(FogRisesRoutine());
		IEnumerator FogRisesRoutine()
		{
			yield return (object)new WaitForSeconds(4f);
			lavaRises.SetActive(false);
		}
	}

	public void TheGloomRises()
	{
		gloomRises.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(FogRisesRoutine());
		IEnumerator FogRisesRoutine()
		{
			yield return (object)new WaitForSeconds(4f);
			gloomRises.SetActive(false);
		}
	}

	public void TheGhostsRise()
	{
		ghostsRise.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(FogRisesRoutine());
		IEnumerator FogRisesRoutine()
		{
			yield return (object)new WaitForSeconds(4f);
			ghostsRise.SetActive(false);
		}
	}

	private string GetMainInteractPrompt(Item item)
	{
		return LocalizedText.GetText(item.UIData.mainInteractPrompt);
	}

	public string GetSecondaryInteractPrompt(Item item)
	{
		return LocalizedText.GetText(item.UIData.secondaryInteractPrompt);
	}

	public void StartNumb()
	{
		DOTweenModuleUI.DOFade(staminaCanvasGroup, 0f, 1f);
		DOTweenModuleUI.DOFade(mushroomsCanvasGroup, 1f, 1f);
		((Component)mushroomsCanvasGroup).gameObject.SetActive(true);
	}

	public void StopNumb()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		DOTweenModuleUI.DOFade(staminaCanvasGroup, 1f, 1f);
		TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(DOTweenModuleUI.DOFade(mushroomsCanvasGroup, 0f, 1f), (TweenCallback)(() =>
		{
			((Component)mushroomsCanvasGroup).gameObject.SetActive(false);
		}));
	}

	public void Quicksave()
	{
		quickSave.SetActive(true);
		((MonoBehaviour)this).Invoke("EndQuicksave", 2f);
	}

	private void EndQuicksave()
	{
		quickSave.SetActive(false);
	}
}
