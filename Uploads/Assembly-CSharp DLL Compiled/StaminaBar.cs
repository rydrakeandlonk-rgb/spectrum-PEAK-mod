using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
	public Image backing;

	public RectTransform fullBar;

	public RectTransform staminaBar;

	public Image staminaGlow;

	public Image extraStaminaGlow;

	public RectTransform maxStaminaBar;

	public RectTransform staminaBarOutline;

	public RectTransform staminaBarOutlineOverflowBar;

	public RectTransform extraBar;

	public RectTransform extraBarStamina;

	public RectTransform extraBarOutline;

	public Image extraStaminaIcon;

	public Image rainbowStamina;

	[HideInInspector]
	public BarAffliction[] afflictions;

	public BarAffliction petrifyAffliction;

	public float staminaBarOffset;

	private float desiredStaminaSize;

	private float desiredMaxStaminaSize;

	private float desiredExtraStaminaSize;

	public float minAfflictionWidth = 60f;

	public float minStaminaBarWidth = 20f;

	public TextMeshProUGUI moraleBoostText;

	public Animator moraleBoostAnimator;

	public GameObject shield;

	public GameObject campfire;

	public Color defaultBackingColor;

	public Color outOfStaminaBackingColor;

	private float TAU;

	public SFX_Instance noStaminaSFX;

	private float cachedExtraStam;

	private float allAfflictionSizes;

	private bool outOfStamina;

	private float sinTime;

	private bool sequencingExtraBar;

	private Coroutine rainbowRoutine;

	private DOTweenTMPAnimator animator;

	private void Start()
	{
		afflictions = ((Component)((Component)this).transform.parent).GetComponentsInChildren<BarAffliction>();
		TAU = MathF.PI * 2f;
		BarAffliction[] array = afflictions;
		for (int i = 0; i < array.Length; i++)
		{
			((Component)array[i]).gameObject.SetActive(false);
		}
	}

	public void ChangeBar()
	{
		for (int i = 0; i < afflictions.Length; i++)
		{
			afflictions[i].ChangeAffliction(this);
		}
	}

	private void Update()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected Obj, but got Unknown
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.observedCharacter == (Object)null)
		{
			return;
		}
		for (int i = 0; i < afflictions.Length; i++)
		{
			afflictions[i].UpdateAffliction(this);
		}
		desiredStaminaSize = Mathf.Max(0f, Character.observedCharacter.data.currentStamina * fullBar.sizeDelta.x + staminaBarOffset);
		if (Character.observedCharacter.data.currentStamina <= 0.005f)
		{
			if (!outOfStamina)
			{
				outOfStamina = true;
				OutOfStaminaPulse();
			}
		}
		else
		{
			outOfStamina = false;
		}
		float num = Time.deltaTime * 10f;
		staminaBar.sizeDelta = new Vector2(Mathf.Lerp(staminaBar.sizeDelta.x, desiredStaminaSize, num), staminaBar.sizeDelta.y);
		Color color = ((Graphic)staminaGlow).color;
		float num2 = Mathf.Clamp01((staminaBar.sizeDelta.x - desiredStaminaSize) * 0.5f);
		sinTime += num * num2;
		color.a = num2 * 0.4f - Mathf.Abs(Mathf.Sin(sinTime)) * 0.2f;
		((Graphic)staminaGlow).color = color;
		desiredMaxStaminaSize = Mathf.Max(0f, Character.observedCharacter.GetMaxStamina() * fullBar.sizeDelta.x + staminaBarOffset);
		maxStaminaBar.sizeDelta = new Vector2(Mathf.Lerp(maxStaminaBar.sizeDelta.x, desiredMaxStaminaSize, num), maxStaminaBar.sizeDelta.y);
		float statusSum = Character.observedCharacter.refs.afflictions.statusSum;
		staminaBarOutline.sizeDelta = new Vector2(14f + Mathf.Max(1f, statusSum) * fullBar.sizeDelta.x, staminaBarOutline.sizeDelta.y);
		((Component)staminaBarOutlineOverflowBar).gameObject.SetActive((double)statusSum > 1.005);
		((Component)staminaBar).gameObject.SetActive(staminaBar.sizeDelta.x > minStaminaBarWidth);
		((Component)maxStaminaBar).gameObject.SetActive(maxStaminaBar.sizeDelta.x > minStaminaBarWidth);
		bool activeSelf = ((Component)petrifyAffliction).gameObject.activeSelf;
		bool flag = (Character.observedCharacter.data.extraStamina > 0f) | activeSelf;
		if (!((Component)extraBar).gameObject.activeSelf & flag)
		{
			extraBar.sizeDelta = Vector2.zero;
			ShortcutExtensions.DOKill((Component)(object)extraBar, false);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(extraBar, new Vector2(45f, 45f), 0.25f, false), (Ease)9);
			((Component)extraBar).gameObject.SetActive(true);
			desiredExtraStaminaSize = Mathf.Max(0f, Character.observedCharacter.data.extraStamina * fullBar.sizeDelta.x);
			extraBarOutline.sizeDelta = new Vector2(Mathf.Max(20f, (activeSelf ? fullBar.sizeDelta.x : desiredExtraStaminaSize) + 12f), extraBarOutline.sizeDelta.y);
			extraBarStamina.sizeDelta = new Vector2(desiredExtraStaminaSize, extraBarStamina.sizeDelta.y);
			cachedExtraStam = desiredExtraStaminaSize;
		}
		if (((Component)extraBar).gameObject.activeSelf)
		{
			((Component)extraBarStamina).gameObject.SetActive(extraBarStamina.sizeDelta.x > 6.1f);
			((Component)extraStaminaIcon).gameObject.SetActive(((Component)extraBarStamina).gameObject.activeSelf);
			desiredExtraStaminaSize = Mathf.Max(0f, Character.observedCharacter.data.extraStamina * fullBar.sizeDelta.x);
			cachedExtraStam = Mathf.Lerp(cachedExtraStam, desiredExtraStaminaSize, num);
			if (Mathf.Abs(desiredExtraStaminaSize - cachedExtraStam) < 0.05f)
			{
				extraBarOutline.sizeDelta = new Vector2(Mathf.Lerp(extraBarOutline.sizeDelta.x, Mathf.Max(20f, (activeSelf ? fullBar.sizeDelta.x : desiredExtraStaminaSize) + 12f), num), extraBarOutline.sizeDelta.y);
			}
			else if (desiredExtraStaminaSize + 12f > extraBarOutline.sizeDelta.x)
			{
				extraBarOutline.sizeDelta = new Vector2(Mathf.Max(20f, (activeSelf ? fullBar.sizeDelta.x : desiredExtraStaminaSize) + 12f), extraBarOutline.sizeDelta.y);
			}
			Color color2 = ((Graphic)extraStaminaGlow).color;
			float num3 = Mathf.Clamp01((extraBar.sizeDelta.x - desiredExtraStaminaSize) * 0.5f);
			sinTime += num * num3;
			color2.a = num3 * 0.4f - Mathf.Abs(Mathf.Sin(sinTime)) * 0.2f;
			((Graphic)extraStaminaGlow).color = color2;
			extraBarStamina.sizeDelta = new Vector2(Mathf.Max(6f, cachedExtraStam), extraBarStamina.sizeDelta.y);
			if (!flag && !sequencingExtraBar)
			{
				sequencingExtraBar = true;
				Sequence val = DOTween.Sequence();
				TweenSettingsExtensions.Append(val, (Tween)(object)DOTweenModuleUI.DOSizeDelta(extraBar, new Vector2(extraBar.sizeDelta.x, 0f), 0.2f, false));
				TweenSettingsExtensions.OnComplete<Sequence>(val, (TweenCallback)DisableExtraBar);
			}
		}
		shield.gameObject.SetActive(Character.observedCharacter.data.isInvincible);
		campfire.gameObject.SetActive(!Character.observedCharacter.refs.afflictions.canGetHungry);
		if (sinTime > TAU)
		{
			sinTime -= TAU;
		}
	}

	public void OutOfStaminaPulse()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)backing).color = outOfStaminaBackingColor;
		DOTweenModuleUI.DOColor(backing, defaultBackingColor, 0.5f);
		noStaminaSFX.Play();
	}

	private void DisableExtraBar()
	{
		((Component)extraBar).gameObject.SetActive(false);
		sequencingExtraBar = false;
	}

	public void AddRainbow()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (rainbowRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(rainbowRoutine);
		}
		((Behaviour)rainbowStamina).enabled = true;
		((Graphic)rainbowStamina).color = (GUIManager.instance.photosensitivity ? new Color(0.5f, 0.5f, 0.5f, 0f) : new Color(1f, 1f, 1f, 0f));
		DOTweenModuleUI.DOFade(rainbowStamina, 1f, 0.5f);
	}

	public void RemoveRainbow()
	{
		DOTweenModuleUI.DOFade(rainbowStamina, 0f, 0.5f);
		rainbowRoutine = ((MonoBehaviour)this).StartCoroutine(RemoveRainbowRoutine());
		IEnumerator RemoveRainbowRoutine()
		{
			yield return (object)new WaitForSeconds(0.5f);
			((Behaviour)rainbowStamina).enabled = false;
		}
	}

	public void PlayMoraleBoost(int scoutCount)
	{
		((Behaviour)moraleBoostText).enabled = true;
		((TMP_Text)moraleBoostText).text = LocalizedText.GetText("MORALEBOOST");
		((MonoBehaviour)this).StartCoroutine(MoraleBoostRoutine());
	}

	private IEnumerator MoraleBoostRoutine()
	{
		if (animator == null)
		{
			animator = new DOTweenTMPAnimator((TMP_Text)(object)moraleBoostText);
		}
		animator.Refresh();
		moraleBoostAnimator.Play("Boost", 0, 0f);
		for (int i = 0; i < animator.textInfo.characterCount; i++)
		{
			animator.SetCharScale(i, Vector3.zero);
		}
		yield return null;
		for (int j = 0; j < animator.textInfo.characterCount; j++)
		{
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(animator.DOScaleChar(j, Vector3.one, 0.2f), (Ease)27);
			yield return (object)new WaitForSeconds(0.033f);
		}
		yield return (object)new WaitForSeconds(2f);
		yield return (object)new WaitForSeconds(0.5f);
		((Behaviour)moraleBoostText).enabled = false;
	}
}
