using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class ScaleOnEnable : MonoBehaviour
{
	public float time = 0.25f;

	public Ease easeType = (Ease)30;

	public CanvasGroup canvasGroup;

	private void OnEnable()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.zero;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, Vector3.one, time), easeType);
		if (Object.op_Implicit((Object)(object)canvasGroup))
		{
			canvasGroup.alpha = 0f;
			TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTweenModuleUI.DOFade(canvasGroup, 1f, time), easeType);
		}
	}

	public ScaleOnEnable()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
	}
}
