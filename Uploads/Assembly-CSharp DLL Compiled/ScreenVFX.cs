using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class ScreenVFX : MonoBehaviour
{
	private static readonly int INTENSITY = Shader.PropertyToID("_Intensity");

	public Renderer renderer;

	public float sequenceInitialDuration = 0.25f;

	public float duration = 0.5f;

	public float delay = 0.25f;

	public bool isPetrify;

	private Tweener tween;

	private Sequence sequence;

	private Tween endTween;

	private void Start()
	{
		if (GUIManager.instance.photosensitivity)
		{
			duration *= 2f;
		}
	}

	public void Test()
	{
		Play(1f);
	}

	public void Play(float amount, bool actuallyUseAmount = false)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		((Component)this).gameObject.SetActive(true);
		float num = 1f;
		if (actuallyUseAmount)
		{
			num = amount;
		}
		if (GUIManager.instance.photosensitivity)
		{
			num *= 0.3f;
		}
		if (tween != null)
		{
			TweenExtensions.Kill((Tween)(object)tween, false);
		}
		if (GUIManager.instance.photosensitivity || isPetrify)
		{
			if (sequence != null)
			{
				TweenExtensions.Kill((Tween)(object)sequence, false);
			}
			sequence = DOTween.Sequence();
			TweenSettingsExtensions.OnComplete<Sequence>(TweenSettingsExtensions.SetDelay<Sequence>(TweenSettingsExtensions.Append(TweenSettingsExtensions.Append(sequence, (Tween)(object)ShortcutExtensions.DOFloat(renderer.material, num, INTENSITY, sequenceInitialDuration)), (Tween)(object)ShortcutExtensions.DOFloat(renderer.material, 0f, INTENSITY, duration)), delay), (TweenCallback)Disable);
		}
		else
		{
			renderer.material.SetFloat(INTENSITY, num);
			tween = (Tweener)(object)TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(renderer.material, 0f, INTENSITY, duration), delay), (TweenCallback)Disable);
		}
	}

	public void StartFX(float photosensitive = 0.5f)
	{
		((Component)this).gameObject.SetActive(true);
		float num = 1f;
		_ = duration;
		if (GUIManager.instance.photosensitivity)
		{
			num *= photosensitive;
		}
		if (endTween != null)
		{
			TweenExtensions.Kill(endTween, false);
		}
		else
		{
			renderer.material.SetFloat(INTENSITY, 0f);
		}
		ShortcutExtensions.DOFloat(renderer.material, num, INTENSITY, duration);
	}

	public void EndFX()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		endTween = (Tween)(object)TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(renderer.material, 0f, INTENSITY, duration), (TweenCallback)Disable);
	}

	private void Disable()
	{
		((Component)this).gameObject.SetActive(false);
	}
}
