using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class FadeIn : MonoBehaviour
{
	public Image fade;

	public float prependWaitTime;

	private void Awake()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		Color color = ((Graphic)fade).color;
		color.a = 1f;
		((Graphic)fade).color = color;
		TweenSettingsExtensions.OnComplete<TweenerCore<Color, Color, ColorOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<Color, Color, ColorOptions>>(DOTweenModuleUI.DOFade(fade, 0f, 2f), prependWaitTime), (TweenCallback)Disable);
	}

	private void Disable()
	{
		((Component)this).gameObject.SetActive(false);
	}
}
