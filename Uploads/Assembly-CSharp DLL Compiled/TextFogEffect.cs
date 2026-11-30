using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

public class TextFogEffect : MonoBehaviour
{
	public bool abs;

	public float amplitude = 0.2f;

	public float period = 0.5f;

	public float offset = 0.1f;

	public Gradient colorGradient;

	public bool skewXtop = true;

	public float skewX;

	public bool skewYtop = true;

	public float skewY;

	public bool roundSin;

	public float chunkiness = 1f;

	public float updateChance = 0.1f;

	public float shiftTime = 0.5f;

	protected TMP_Text m_TextComponent;

	protected TMP_TextInfo textInfo;

	public DOTweenTMPAnimator DTanimator;

	private bool destroyed;

	public virtual float colorSpeedMult => 1f;

	private void Awake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		m_TextComponent = ((Component)this).GetComponent<TMP_Text>();
		DTanimator = new DOTweenTMPAnimator(m_TextComponent);
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(TextEffectRoutine());
	}

	private IEnumerator TextEffectRoutine()
	{
		textInfo = m_TextComponent.textInfo;
		int characterCount = textInfo.characterCount;
		while (true)
		{
			UpdateCharacter(Random.Range(0, characterCount));
			yield return (object)new WaitForSeconds(period);
		}
	}

	public virtual void Init()
	{
		textInfo = m_TextComponent.textInfo;
		_ = textInfo.characterCount;
	}

	private void TryDestroy()
	{
		destroyed = true;
		Object.Destroy((Object)(object)this);
	}

	private void LateUpdate()
	{
		_ = destroyed;
	}

	protected virtual void EffectRoutine()
	{
		textInfo = m_TextComponent.textInfo;
		_ = textInfo.characterCount;
	}

	public void UpdateCharacter(int index)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (period != 0f)
		{
			float num = offset * (float)index;
			float num2 = Mathf.Sin((Time.time + num) / period);
			float num3 = 1f + num2 * amplitude;
			if (roundSin)
			{
				num3 = Mathf.Round(num3 * chunkiness) / chunkiness;
			}
			num3 = amplitude;
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(DTanimator.DOOffsetChar(index, Random.insideUnitSphere * num3, shiftTime), (Ease)10);
			float num4 = (Mathf.Sin((Time.time + num) / (period / colorSpeedMult)) + 1f) * 0.5f;
			DTanimator.SetCharColor(index, Color32.op_Implicit(colorGradient.Evaluate(num4)));
		}
	}
}
