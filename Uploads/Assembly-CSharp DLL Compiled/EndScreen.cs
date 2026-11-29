using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.Core;

public class EndScreen : MenuWindow
{
	private struct PipData
	{
		public int playerIdx;

		public TimelineInfo info;
	}

	public enum TimelineNote : byte
	{
		None,
		PassedOut,
		Dead,
		JustPassedOut,
		Died,
		Revived,
		Won,
		WarpedToVoid
	}

	public struct TimelineInfo
	{
		public readonly Biome.BiomeType biome;

		public readonly ushort timestamp;

		public readonly ushort heightRecord;

		public TimelineNote Note { get; private set; }

		public float height => (int)heightRecord;

		public float time => (int)timestamp;

		public bool died
		{
			get
			{
				return Note == TimelineNote.Died;
			}
			set
			{
				SetNote(value, TimelineNote.Died);
			}
		}

		public bool dead
		{
			get
			{
				return Note == TimelineNote.Dead;
			}
			set
			{
				SetNote(value, TimelineNote.Dead);
			}
		}

		public bool revived
		{
			get
			{
				return Note == TimelineNote.Revived;
			}
			set
			{
				SetNote(value, TimelineNote.Revived);
			}
		}

		public bool justPassedOut
		{
			get
			{
				return Note == TimelineNote.JustPassedOut;
			}
			set
			{
				SetNote(value, TimelineNote.JustPassedOut);
			}
		}

		public bool passedOut
		{
			get
			{
				return Note == TimelineNote.PassedOut;
			}
			set
			{
				SetNote(value, TimelineNote.PassedOut);
			}
		}

		public bool won
		{
			get
			{
				return Note == TimelineNote.Won;
			}
			set
			{
				SetNote(value, TimelineNote.Won);
			}
		}

		public bool communed
		{
			get
			{
				return Note == TimelineNote.WarpedToVoid;
			}
			set
			{
				SetNote(value, TimelineNote.WarpedToVoid);
			}
		}

		public TimelineInfo(Biome.BiomeType biomeType, float height, float time, TimelineNote note = TimelineNote.None)
			: this(biomeType, (ushort)Mathf.FloorToInt(height), (ushort)Mathf.FloorToInt(time), note)
		{
		}

		public TimelineInfo(Biome.BiomeType biomeType, ushort height, ushort time, TimelineNote note)
		{
			biome = biomeType;
			heightRecord = height;
			timestamp = time;
			Note = note;
		}

		private void SetNote(bool value, TimelineNote noteType)
		{
			if (!value)
			{
				if (Note == noteType)
				{
					Note = TimelineNote.None;
				}
				return;
			}
			if (noteType != TimelineNote.None)
			{
				_ = Note;
			}
			Note = noteType;
		}
	}

	public static EndScreen instance;

	public const float voidHeightModifier = -1560f;

	public CanvasGroup canvasGroup;

	public AscentData ascentData;

	public bool debug;

	public TMP_Text endTime;

	public EndScreenScoutWindow[] scoutWindows;

	public Color[] debugColors;

	public BadgeData[] debugBadgeUnlocks;

	public BadgeUI badge;

	public Transform badgeParentTF;

	public Transform[] scoutLines;

	public Image[] scouts;

	public Image[] scoutsAtPeak;

	public int pipCount = 100;

	public float waitTime = 5f;

	public RectTransform timelinePanel;

	public Image pip;

	public Image deadPip;

	public Image passedOutPip;

	public Image revivedPip;

	public Material passedOutMaterial;

	public GameObject peakBanner;

	public GameObject peakNadirBanner;

	public GameObject deadBanner;

	public GameObject yourFriendsWonBanner;

	public GameObject miniWinBanner;

	public GameObject buttons;

	public WaitingForPlayersUI WaitingForPlayersUI;

	public Button nextButton;

	public Button returnToAirportButton;

	public Material eyesMaterial;

	private bool forceSelection;

	private bool selectedBadge;

	public GameObject cosmeticUnlockObject;

	public Animator cosmeticUnlockAnimator;

	public TMP_Text cosmeticUnlockTitle;

	public Button cosmeticNextButton;

	public RawImage cosmeticUnlockIcon;

	public GameObject ascentsUnlockObject;

	public Animator ascentsUnlockAnimator;

	public Button ascentsNextButton;

	public GameObject promotionUnlockObject;

	public Animator promotionUnlockAnimator;

	public TMP_Text promotionUnlockTitle;

	public TMP_Text promotionNextAscentUnlockText;

	public Button promotionNextButton;

	public Image promotionUnlockIcon;

	private bool inPopupView;

	private Image[] oldPip = new Image[4];

	public override bool openOnStart => false;

	public override Selectable objectToSelectOnOpen => null;

	public override bool selectOnOpen => false;

	private void Awake()
	{
		instance = this;
	}

	protected override void Start()
	{
		base.Start();
		((MonoBehaviour)this).StartCoroutine(EndSequenceRoutine());
	}

	protected override void Initialize()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		((UnityEvent)nextButton.onClick).AddListener((UnityAction)Next);
		((UnityEvent)cosmeticNextButton.onClick).AddListener((UnityAction)PopupNext);
		((UnityEvent)ascentsNextButton.onClick).AddListener((UnityAction)PopupNext);
		((UnityEvent)promotionNextButton.onClick).AddListener((UnityAction)PopupNext);
	}

	private void Next()
	{
		forceSelection = false;
		((Component)WaitingForPlayersUI).gameObject.SetActive(true);
		Singleton<GameOverHandler>.Instance.LocalPlayerHasClosedEndScreen();
	}

	private IEnumerator EndSequenceRoutine()
	{
		UIInputHandler.SetSelectedObject(null);
		canvasGroup.alpha = 0f;
		DOTweenModuleUI.DOFade(canvasGroup, 1f, 1f);
		List<Character> activeCharacters = Character.AllCharacters.Where((Character c) => ((MonoBehaviourPun)c).photonView.IsOwnerActive && PlayerHandler.TryGetPlayer(((MonoBehaviourPun)c).photonView.OwnerActorNr, out var _)).ToList();
		_ = activeCharacters.Count;
		_ = Character.AllCharacters.Count;
		for (int num = 0; num < scoutWindows.Length; num++)
		{
			if (num < activeCharacters.Count)
			{
				((Component)scoutWindows[num]).gameObject.SetActive(true);
				scoutWindows[num].Init(activeCharacters[num]);
			}
			else
			{
				((Component)scoutWindows[num]).gameObject.SetActive(false);
			}
		}
		((Component)endTime).gameObject.SetActive(false);
		buttons.SetActive(false);
		peakBanner.SetActive(Character.localCharacter.refs.stats.won && !Character.localCharacter.refs.stats.wonViaNadir && !RunSettings.isMiniRun);
		peakNadirBanner.SetActive(Character.localCharacter.refs.stats.won && Character.localCharacter.refs.stats.wonViaNadir && !RunSettings.isMiniRun);
		miniWinBanner.SetActive(Character.localCharacter.refs.stats.won && RunSettings.isMiniRun);
		yourFriendsWonBanner.SetActive(!Character.localCharacter.refs.stats.won && Character.localCharacter.refs.stats.somebodyElseWon);
		deadBanner.SetActive(!Character.localCharacter.refs.stats.won && !Character.localCharacter.refs.stats.somebodyElseWon);
		cosmeticUnlockObject.SetActive(false);
		yield return (object)new WaitForSeconds(2f);
		try
		{
			endTime.text = GetTimeString(RunManager.Instance.TimeSinceRunStarted);
			((Component)endTime).gameObject.SetActive(true);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		if (Character.localCharacter.refs.stats.won)
		{
			Singleton<AchievementManager>.Instance.TestTimeAchievements();
		}
		yield return (object)new WaitForSeconds(1f);
		yield return ((MonoBehaviour)this).StartCoroutine(TimelineRoutine(activeCharacters));
		yield return (object)new WaitForSeconds(0.25f);
		List<int> completedAscentsThisRun = Singleton<AchievementManager>.Instance.runBasedValueData.completedAscentsThisRun;
		yield return ((MonoBehaviour)this).StartCoroutine(AscentRoutine(completedAscentsThisRun));
		yield return (object)new WaitForSeconds(0.25f);
		selectedBadge = false;
		yield return ((MonoBehaviour)this).StartCoroutine(BadgeRoutine());
		buttons.SetActive(true);
		forceSelection = true;
		while (forceSelection)
		{
			if (!selectedBadge || UIInputHandler.ShouldUpdateSelection())
			{
				UIInputHandler.SetSelectedObject(((Component)returnToAirportButton).gameObject);
			}
			yield return null;
		}
	}

	private string GetTimeString(float totalSeconds)
	{
		int num = Mathf.FloorToInt(totalSeconds);
		int num2 = num / 3600;
		int num3 = num % 3600 / 60;
		int num4 = num % 60;
		return $"{num2}:{num3:00}:{num4:00}";
	}

	private IEnumerator TimelineRoutine(List<Character> allCharacters)
	{
		for (int i = 0; i < scouts.Length; i++)
		{
			((Component)scouts[i]).gameObject.SetActive(false);
			((Component)scoutsAtPeak[i]).gameObject.SetActive(false);
		}
		for (int num = allCharacters.Count - 1; num >= 0; num--)
		{
			if ((Object)(object)allCharacters[num] == (Object)null)
			{
				allCharacters.RemoveAt(num);
			}
			else if (allCharacters[num].refs.stats.timelineInfo.Count == 0)
			{
				allCharacters.RemoveAt(num);
			}
		}
		for (int j = 0; j < allCharacters.Count; j++)
		{
			if (j < scouts.Length)
			{
				Color playerColor = allCharacters[j].refs.customization.PlayerColor;
				playerColor.a = 1f;
				((Graphic)scouts[j]).color = playerColor;
				((Graphic)scoutsAtPeak[j]).color = ((Graphic)scouts[j]).color;
			}
		}
		yield return (object)new WaitForSeconds(0.1f);
		List<List<TimelineInfo>> timelineInfos = new List<List<TimelineInfo>>();
		for (int k = 0; k < allCharacters.Count; k++)
		{
			timelineInfos.Add(allCharacters[k].refs.stats.timelineInfo);
		}
		for (int l = 0; l < timelineInfos.Count; l++)
		{
			if (l < scouts.Length)
			{
				((Component)scouts[l]).gameObject.SetActive(true);
			}
		}
		int num2 = 1;
		for (int m = 0; m < timelineInfos.Count; m++)
		{
			if (timelineInfos[m].Count > num2)
			{
				num2 = timelineInfos[m].Count;
			}
		}
		float maxTime = Character.localCharacter.refs.stats.GetFinalTimelineInfo().time;
		float startTime = Character.localCharacter.refs.stats.GetFirstTimelineInfo().time;
		maxTime -= startTime;
		if (maxTime == 0f)
		{
			maxTime = 1f;
		}
		List<PipData> list = new List<PipData>();
		for (int n = 0; n < scouts.Length && n < timelineInfos.Count; n++)
		{
			for (int num3 = 0; num3 < timelineInfos[n].Count; num3++)
			{
				list.Add(new PipData
				{
					playerIdx = n,
					info = timelineInfos[n][num3]
				});
			}
		}
		IOrderedEnumerable<PipData> orderedEnumerable = list.OrderBy((PipData data) => data.info.timestamp);
		float num4 = 5f * Mathf.Min(7200f, maxTime) / 7200f;
		float realSecondsToReportSeconds = maxTime / num4;
		float nextYield = Time.deltaTime * realSecondsToReportSeconds + startTime;
		int numBadPips = 0;
		foreach (PipData pipData in orderedEnumerable)
		{
			TimelineInfo info = pipData.info;
			if (info.height > 1300f && (float)(int)pipData.info.timestamp < startTime + maxTime - 10f)
			{
				numBadPips++;
				continue;
			}
			for (; (float)(int)pipData.info.timestamp > nextYield; nextYield += Time.deltaTime * realSecondsToReportSeconds)
			{
				yield return null;
			}
			DrawPip(pipData.playerIdx, pipData.info, maxTime, startTime, ((Graphic)scouts[pipData.playerIdx]).color);
			info = pipData.info;
			if (info.dead)
			{
				continue;
			}
			info = pipData.info;
			if (!info.died)
			{
				info = pipData.info;
				float num5 = info.height;
				info = pipData.info;
				if (info.biome == Biome.BiomeType.Void && !info.won)
				{
					num5 += -1560f;
				}
				scoutWindows[pipData.playerIdx].UpdateAltitude(CharacterStats.UnitsToMeters(num5));
			}
		}
		_ = numBadPips;
		for (int i2 = 0; i2 < timelineInfos.Count; i2++)
		{
			if (timelineInfos[i2].Count > 0)
			{
				CheckPeak(i2, timelineInfos[i2][timelineInfos[i2].Count - 1]);
				yield return (object)new WaitForSeconds(0.25f);
			}
		}
	}

	private List<BadgeData> GetBadgeUnlocks()
	{
		List<BadgeData> list = new List<BadgeData>();
		foreach (ACHIEVEMENTTYPE item in Singleton<AchievementManager>.Instance.runBasedValueData.achievementsEarnedThisRun)
		{
			BadgeData badgeData = GUIManager.instance.mainBadgeManager.GetBadgeData(item);
			if ((Object)(object)badgeData != (Object)null)
			{
				list.Add(badgeData);
			}
		}
		return list;
	}

	private IEnumerator AscentRoutine(List<int> completedAscentsThisRun)
	{
		if (completedAscentsThisRun.Count > 0 && completedAscentsThisRun[0] == 0)
		{
			yield return AscentsUnlockRoutine();
		}
		for (int i = 0; i < completedAscentsThisRun.Count; i++)
		{
			yield return (object)new WaitForSeconds(0.5f);
			yield return PromotionUnlockRoutine(completedAscentsThisRun[i]);
		}
		yield return null;
	}

	private IEnumerator BadgeRoutine()
	{
		BadgeManager bm = ((Component)this).GetComponent<BadgeManager>();
		bm.InheritData(GUIManager.instance.mainBadgeManager);
		List<BadgeData> badgeUnlocks = GetBadgeUnlocks();
		List<ACHIEVEMENTTYPE> achievementsEarnedThisRun = Singleton<AchievementManager>.Instance.runBasedValueData.achievementsEarnedThisRun;
		bool flag = false;
		bool flag2 = false;
		bool unlockedCrown = false;
		bool unlockedMedal = false;
		for (int i = 0; i < achievementsEarnedThisRun.Count; i++)
		{
			if (achievementsEarnedThisRun[i] >= ACHIEVEMENTTYPE.TriedYourBestBadge && achievementsEarnedThisRun[i] <= ACHIEVEMENTTYPE.EnduranceBadge)
			{
				flag = true;
			}
		}
		for (int j = 0; j < achievementsEarnedThisRun.Count; j++)
		{
			if (achievementsEarnedThisRun[j] >= ACHIEVEMENTTYPE.TriedYourBestBadge && achievementsEarnedThisRun[j] <= ACHIEVEMENTTYPE.RuleZeroBadge && (achievementsEarnedThisRun[j] < ACHIEVEMENTTYPE.Ascent1 || achievementsEarnedThisRun[j] > ACHIEVEMENTTYPE.Ascent7) && achievementsEarnedThisRun[j] != ACHIEVEMENTTYPE.Ascent8)
			{
				flag2 = true;
			}
		}
		if (flag && Singleton<AchievementManager>.Instance.AllBaseAchievementsUnlocked())
		{
			unlockedCrown = true;
		}
		if (flag2 && Singleton<AchievementManager>.Instance.AllSixtyFourAchievementsUnlocked())
		{
			unlockedMedal = true;
		}
		for (int k = 0; k < badgeUnlocks.Count; k++)
		{
			BadgeUI newBadge = Object.Instantiate<BadgeUI>(badge, badgeParentTF);
			newBadge.manager = bm;
			newBadge.Init(badgeUnlocks[k], onEndScreen: true);
			DOTweenModuleUI.DOFade(newBadge.canvasGroup, 1f, 0.2f);
			((Component)newBadge).transform.localScale = Vector3.one * 1.5f;
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)newBadge).transform, 1f, 0.25f), (Ease)27);
			List<CustomizationOption> list = Singleton<Customization>.Instance.TryGetUnlockedCosmetics(badgeUnlocks[k]);
			foreach (CustomizationOption cosmetic in list)
			{
				yield return (object)new WaitForSeconds(0.2f);
				yield return CosmeticUnlockRoutine(cosmetic);
			}
			if (k == 0)
			{
				UIInputHandler.SetSelectedObject(((Component)newBadge).gameObject);
				selectedBadge = true;
			}
			yield return (object)new WaitForSeconds(0.2f);
		}
		if (unlockedCrown)
		{
			yield return CosmeticUnlockRoutine(Singleton<Customization>.Instance.crownHat);
			yield return (object)new WaitForSeconds(0.5f);
		}
		if (unlockedMedal)
		{
			yield return CosmeticUnlockRoutine(Singleton<Customization>.Instance.ascendantMedal);
			yield return (object)new WaitForSeconds(0.5f);
		}
	}

	public void PopupNext()
	{
		inPopupView = false;
	}

	private IEnumerator CosmeticUnlockRoutine(CustomizationOption cosmetic)
	{
		cosmeticUnlockObject.SetActive(true);
		string text = LocalizedText.GetText("NEWHAT");
		if (cosmetic.type == Customization.Type.Accessory || cosmetic.type == Customization.Type.Eyes || cosmetic.type == Customization.Type.Medal)
		{
			text = LocalizedText.GetText("NEWLOOK");
		}
		if (cosmetic.type == Customization.Type.Fit)
		{
			text = LocalizedText.GetText("NEWFIT");
		}
		cosmeticUnlockTitle.text = text;
		cosmeticUnlockIcon.texture = cosmetic.texture;
		Shadow component = ((Component)cosmeticUnlockIcon).GetComponent<Shadow>();
		if (Object.op_Implicit((Object)(object)component))
		{
			((Behaviour)component).enabled = cosmetic.type == Customization.Type.Eyes;
		}
		((Graphic)cosmeticUnlockIcon).material = ((cosmetic.type == Customization.Type.Eyes) ? eyesMaterial : null);
		inPopupView = true;
		while (inPopupView)
		{
			UIInputHandler.SetSelectedObject(((Component)cosmeticNextButton).gameObject);
			yield return null;
		}
		cosmeticUnlockAnimator.Play("Done", 0, 0f);
		yield return (object)new WaitForSeconds(0.25f);
		cosmeticUnlockObject.SetActive(false);
	}

	private IEnumerator AscentsUnlockRoutine()
	{
		ascentsUnlockObject.SetActive(true);
		inPopupView = true;
		while (inPopupView)
		{
			UIInputHandler.SetSelectedObject(((Component)ascentsNextButton).gameObject);
			yield return null;
		}
		ascentsUnlockAnimator.Play("Done", 0, 0f);
		yield return (object)new WaitForSeconds(0.25f);
		ascentsUnlockObject.SetActive(false);
	}

	private IEnumerator PromotionUnlockRoutine(int ascent)
	{
		promotionUnlockObject.SetActive(true);
		string localizedReward = ascentData.ascents[ascent + 2].localizedReward;
		promotionUnlockTitle.text = localizedReward;
		if (ascent < ascentData.ascents.Count - 3)
		{
			promotionNextAscentUnlockText.text = LocalizedText.GetText("UNLOCKED").Replace("#", ascentData.ascents[ascent + 3].localizedTitle);
		}
		else
		{
			promotionNextAscentUnlockText.text = "";
		}
		promotionUnlockIcon.sprite = ascentData.ascents[ascent + 2].sashSprite;
		inPopupView = true;
		while (inPopupView)
		{
			UIInputHandler.SetSelectedObject(((Component)promotionNextButton).gameObject);
			yield return null;
		}
		promotionUnlockAnimator.Play("Done", 0, 0f);
		yield return (object)new WaitForSeconds(0.25f);
		promotionUnlockObject.SetActive(false);
		if (ascent == 7)
		{
			yield return CosmeticUnlockRoutine(Singleton<Customization>.Instance.goatHat);
		}
	}

	private float GetRandom(float nudge)
	{
		return Random.Range(-1f + nudge, 0f + nudge);
	}

	public void DrawPip(int playerIndex, TimelineInfo info, float maxTime, float startTime, Color color)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		if (!info.dead)
		{
			Image val = Object.Instantiate<Image>(info.revived ? revivedPip : (info.justPassedOut ? passedOutPip : (info.died ? deadPip : pip)), scoutLines[playerIndex]);
			((Graphic)val).color = color;
			((Graphic)((Component)((Component)val).transform.GetChild(0)).GetComponent<Image>()).color = ((Graphic)val).color;
			float num = 1200f;
			if (debug)
			{
				num = 1f;
			}
			float num2 = ((info.biome == Biome.BiomeType.Void && !info.won) ? (info.height + -1560f) : info.height);
			((Component)val).transform.localPosition = new Vector3(timelinePanel.sizeDelta.x * Mathf.Clamp01((info.time - startTime) / maxTime), timelinePanel.sizeDelta.y * Mathf.Clamp(num2 / num, -1.5f, 1f), 0f);
			Transform transform = ((Component)val).transform;
			transform.localPosition += Vector3.up * (float)playerIndex * 2f;
			((Component)scouts[playerIndex]).transform.localPosition = ((Component)val).transform.localPosition;
			if (Object.op_Implicit((Object)(object)oldPip[playerIndex]))
			{
				((Component)val).transform.right = ((Component)oldPip[playerIndex]).transform.position - ((Component)val).transform.position;
				((Graphic)val).rectTransform.sizeDelta = new Vector2(Vector3.Distance(((Component)val).transform.position, ((Component)oldPip[playerIndex]).transform.position) / ((Transform)timelinePanel).lossyScale.x, 1.5f);
			}
			if (info.died)
			{
				((Component)scouts[playerIndex]).gameObject.SetActive(false);
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
			}
			if (info.justPassedOut)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
			}
			else if (info.passedOut)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(0)).GetComponent<Image>()).material = passedOutMaterial;
			}
			if (info.revived)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
				((Component)((Component)val).transform.GetChild(0)).gameObject.SetActive(false);
				((Component)scouts[playerIndex]).gameObject.SetActive(true);
			}
			oldPip[playerIndex] = val;
		}
	}

	public void CheckPeak(int playerIndex, TimelineInfo timelineInfo)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (playerIndex < scouts.Length && timelineInfo.time >= 0.99f && timelineInfo.height >= 1f && !((Component)scoutsAtPeak[playerIndex]).gameObject.activeSelf && !timelineInfo.dead && timelineInfo.won)
		{
			((Component)scouts[playerIndex]).gameObject.SetActive(false);
			((Component)scoutsAtPeak[playerIndex]).gameObject.SetActive(true);
			((Component)scoutsAtPeak[playerIndex]).transform.SetSiblingIndex(1);
			((Graphic)scoutsAtPeak[playerIndex]).rectTransform.sizeDelta = Vector2.op_Implicit(Vector3.zero);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(((Graphic)scoutsAtPeak[playerIndex]).rectTransform, Vector2.op_Implicit(Vector3.one * 15f), 0.25f, false), (Ease)27);
		}
	}

	public void ReturnToAirport()
	{
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Basic, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true));
	}
}
