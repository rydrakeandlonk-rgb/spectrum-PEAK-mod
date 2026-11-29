using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Peak.Afflictions;
using UnityEngine;

namespace Peak;

public class InfiniteStamSphere : MonoBehaviour
{
	public float volume = 0.3f;

	private Character attachedCharacter;

	public AudioSource SFX;

	private bool destroying;

	public void Initialize(Character character, float sphereRadius, float duration)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		attachedCharacter = character;
		((Component)this).transform.localScale = Vector3.zero;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, Vector3.one * sphereRadius * 2f, 0.5f), (Ease)27);
		SFX.volume = 0f;
		DOTweenModuleAudio.DOFade(SFX, volume, 0.5f);
	}

	private void Update()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)attachedCharacter != (Object)null)
		{
			((Component)this).transform.position = attachedCharacter.Center;
			if (!destroying && !attachedCharacter.refs.afflictions.HasAfflictionType(Affliction.AfflictionType.RadiateInfiniteStam, out var _))
			{
				TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, Vector3.zero, 0.5f), (Ease)26);
				DOTweenModuleAudio.DOFade(SFX, 0f, 0.5f);
				Object.Destroy((Object)(object)((Component)this).gameObject, 0.5f);
				destroying = true;
			}
		}
	}
}
