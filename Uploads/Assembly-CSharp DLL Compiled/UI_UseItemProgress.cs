using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class UI_UseItemProgress : MonoBehaviour
{
	public Image fill;

	public Image empty;

	private bool constantUseInteractableExists => Interaction.instance.currentHeldInteractible != null;

	private void Update()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Character.localCharacter == (Object)null))
		{
			_ = (Object)(object)Character.localCharacter.data.currentItem != (Object)null;
			bool flag = UpdateFillAmount();
			if (!((Behaviour)fill).enabled & flag)
			{
				ShortcutExtensions.DOKill((Component)(object)((Component)this).transform, false);
				((Component)this).transform.localScale = Vector3.zero;
				TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, 1f, 0.25f), (Ease)27);
			}
			((Behaviour)fill).enabled = flag;
			((Behaviour)empty).enabled = ((Behaviour)fill).enabled;
		}
	}

	private bool UpdateFillAmount()
	{
		bool flag = (Object)(object)Character.localCharacter.data.currentItem != (Object)null;
		if (Character.localCharacter.refs.items.climbingSpikeCastProgress > 0f)
		{
			fill.fillAmount = Character.localCharacter.refs.items.climbingSpikeCastProgress;
			return true;
		}
		if (flag && Character.localCharacter.data.currentItem.shouldShowCastProgress)
		{
			float progress = Character.localCharacter.data.currentItem.progress;
			if (progress > 0f)
			{
				fill.fillAmount = progress;
				return true;
			}
		}
		else if (constantUseInteractableExists && Interaction.instance.constantInteractableProgress > 0f)
		{
			fill.fillAmount = Interaction.instance.constantInteractableProgress;
			return true;
		}
		return false;
	}
}
