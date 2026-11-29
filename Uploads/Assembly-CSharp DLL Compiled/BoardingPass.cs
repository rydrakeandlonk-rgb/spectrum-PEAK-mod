using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.Core;

public class BoardingPass : MenuWindow
{
	public TMP_Text playerName;

	public TMP_Text ascentTitle;

	public TMP_Text ascentDesc;

	public GameObject reward;

	public Image rewardImage;

	public TextMeshProUGUI rewardText;

	public Image[] players;

	private int _ascentIndex;

	[Obsolete("DO NOT USE THIS! Use Ascents.MAX_ASCENT instead!")]
	private int maxAscent = 9;

	private int maxUnlockedAscent;

	public AirportCheckInKiosk kiosk;

	public CustomOptionsWindow customOptionsWindow;

	public Color defaultColor;

	public Color customColor;

	public Button incrementAscentButton;

	public Button decrementAscentButton;

	public Button customRunButton;

	public Button customOptionsButton;

	public Button startGameButton;

	public Button closeButton;

	public AscentData ascentData;

	public CanvasGroup canvasGroup;

	public bool openingFromCustomWindow;

	public Animator anim;

	public override bool openOnStart => false;

	public override bool selectOnOpen => true;

	public override bool closeOnPause => true;

	public override bool closeOnUICancel => true;

	public override bool autoHideOnClose => false;

	public int ascentIndex
	{
		get
		{
			return _ascentIndex;
		}
		set
		{
			_ascentIndex = value;
		}
	}

	public override Selectable objectToSelectOnOpen
	{
		get
		{
			if (((Component)customRunButton).gameObject.activeInHierarchy && !((Selectable)decrementAscentButton).interactable && !((Selectable)incrementAscentButton).interactable)
			{
				return (Selectable)(object)customRunButton;
			}
			if (((Component)decrementAscentButton).gameObject.activeInHierarchy)
			{
				return (Selectable)(object)decrementAscentButton;
			}
			if (((Component)incrementAscentButton).gameObject.activeInHierarchy)
			{
				return (Selectable)(object)incrementAscentButton;
			}
			return (Selectable)(object)startGameButton;
		}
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
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		((UnityEvent)incrementAscentButton.onClick).AddListener((UnityAction)IncrementAscent);
		((UnityEvent)decrementAscentButton.onClick).AddListener((UnityAction)DecrementAscent);
		((UnityEvent)customRunButton.onClick).AddListener((UnityAction)ToggleCustom);
		((UnityEvent)customOptionsButton.onClick).AddListener((UnityAction)OpenCustom);
		((UnityEvent)startGameButton.onClick).AddListener((UnityAction)StartGame);
		((UnityEvent)closeButton.onClick).AddListener((UnityAction)Close);
		UpdateAscent();
	}

	private void InitMaxAscent()
	{
		maxUnlockedAscent = 0;
		Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out maxUnlockedAscent);
	}

	protected override void OnOpen()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		playerName.text = Character.localCharacter.characterName;
		List<Character> allCharacters = Character.AllCharacters;
		for (int i = 0; i < players.Length; i++)
		{
			if (allCharacters.Count > i)
			{
				((Component)players[i]).gameObject.SetActive(true);
				((Graphic)players[i]).color = allCharacters[i].refs.customization.PlayerColor;
			}
			else
			{
				((Component)players[i]).gameObject.SetActive(false);
			}
		}
		if (openingFromCustomWindow)
		{
			openingFromCustomWindow = false;
			anim.Play("BoardingPassIn", 0, 1f);
			canvasGroup.alpha = 1f;
		}
		else
		{
			canvasGroup.alpha = 0f;
			DOTweenModuleUI.DOFade(canvasGroup, 1f, 0.5f);
		}
		UpdateAscent();
	}

	protected override void OnClose()
	{
		((MonoBehaviour)this).StartCoroutine(CloseRoutine());
	}

	private IEnumerator CloseRoutine()
	{
		TweenerCore<float, float, FloatOptions> tween = DOTweenModuleUI.DOFade(canvasGroup, 0f, 0.2f);
		while (TweenExtensions.IsPlaying((Tween)(object)tween))
		{
			if (isOpen)
			{
				TweenExtensions.Kill((Tween)(object)tween, false);
				yield break;
			}
			yield return null;
		}
		if (!isOpen)
		{
			HideIt();
		}
	}

	private void HideIt()
	{
		Hide();
	}

	private void UpdateAscent()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		((Component)customRunButton).GetComponent<Animator>().SetFloat("Custom", (float)(RunSettings.IsCustomRun ? 1 : 0));
		maxUnlockedAscent = Singleton<AchievementManager>.Instance.GetMaxAscent();
		int num = Mathf.Min(8, maxUnlockedAscent);
		((Selectable)incrementAscentButton).interactable = ascentIndex < num && !RunSettings.IsCustomRun;
		((Selectable)decrementAscentButton).interactable = ascentIndex > -1 && !RunSettings.IsCustomRun;
		ascentTitle.text = ascentData.ascents[ascentIndex + 2].localizedTitle;
		((Graphic)ascentTitle).color = (RunSettings.IsCustomRun ? customColor : defaultColor);
		ascentDesc.text = ascentData.ascents[ascentIndex + 2].localizedDescription;
		if (ascentIndex >= 2)
		{
			TMP_Text val = ascentDesc;
			val.text = val.text + "\n\n<alpha=#CC><size=70%>" + LocalizedText.GetText("ANDALLOTHER");
		}
		((Component)customOptionsButton).gameObject.SetActive(false);
		if (RunSettings.IsCustomRun)
		{
			((Component)customOptionsButton).gameObject.SetActive(true);
			((Component)customOptionsButton).GetComponent<Animator>().SetFloat("Custom", 1f);
			ascentTitle.text = ascentData.ascents[0].localizedTitle;
			ascentDesc.text = ascentData.ascents[0].localizedDescription;
			reward.gameObject.SetActive(false);
		}
		else if (ascentIndex == maxUnlockedAscent && ascentIndex > -1 && ascentIndex < 9)
		{
			reward.gameObject.SetActive(true);
			((TMP_Text)rewardText).text = ascentData.ascents[ascentIndex + 2].localizedReward;
			((Graphic)rewardImage).color = ascentData.ascents[ascentIndex + 2].color;
		}
		else
		{
			reward.gameObject.SetActive(false);
		}
	}

	public void IncrementAscent()
	{
		ascentIndex++;
		UpdateAscent();
	}

	public void DecrementAscent()
	{
		ascentIndex--;
		UpdateAscent();
	}

	public void StartGame()
	{
		if (RunSettings.IsCustomRun)
		{
			ascentIndex = 0;
		}
		kiosk.StartGame(ascentIndex);
	}

	private void ToggleCustom()
	{
		if (!LoadingScreenHandler.loading)
		{
			RunSettings.IsCustomRun = !RunSettings.IsCustomRun;
			UpdateAscent();
		}
	}

	public void OpenCustom()
	{
		Close();
		customOptionsWindow.Open();
	}
}
