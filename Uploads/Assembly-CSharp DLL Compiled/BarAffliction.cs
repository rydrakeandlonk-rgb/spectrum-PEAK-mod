using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class BarAffliction : MonoBehaviour
{
	public RectTransform rtf;

	public Image icon;

	public float size;

	public CharacterAfflictions.STATUSTYPE afflictionType;

	public bool isPetrify;

	public float width
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return rtf.sizeDelta.x;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			rtf.sizeDelta = new Vector2(value, rtf.sizeDelta.y);
		}
	}

	public void OnEnable()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Component)icon).transform.localScale = Vector3.zero;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)icon).transform, 1f, 0.5f), (Ease)24);
	}

	public void ChangeAffliction(StaminaBar bar)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.observedCharacter == (Object)null)
		{
			return;
		}
		float num = 0f;
		num = ((!isPetrify) ? Character.observedCharacter.refs.afflictions.GetCurrentStatus(afflictionType) : ((float)Character.observedCharacter.data.petrifyAmount / 100f));
		size = bar.fullBar.sizeDelta.x * num;
		if (num > 0.01f)
		{
			if (size < bar.minAfflictionWidth)
			{
				size = bar.minAfflictionWidth;
			}
			((Component)this).gameObject.SetActive(true);
		}
		else
		{
			((Component)this).gameObject.SetActive(false);
		}
	}

	public void UpdateAffliction(StaminaBar bar)
	{
		if (size == 0f)
		{
			width = 0f;
		}
		else if (Mathf.Approximately(width, size))
		{
			width = size;
		}
		else
		{
			width = Mathf.Lerp(width, size, Mathf.Min(Time.deltaTime * 10f, 0.1f));
		}
	}
}
