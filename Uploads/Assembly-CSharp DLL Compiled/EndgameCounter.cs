using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

public class EndgameCounter : MonoBehaviour
{
	public CanvasGroup counterGroup;

	public CanvasGroup winGroup;

	public CanvasGroup loseGroup;

	public TextMeshProUGUI counter;

	public void UpdateCounter(int value)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((Component)counterGroup).gameObject.SetActive(true);
		DOTweenModuleUI.DOFade(counterGroup, 1f, 0.25f);
		((TMP_Text)counter).text = value.ToString() ?? "";
		((TMP_Text)counter).transform.localScale = Vector3.one * 2f;
		((TMP_Text)counter).alpha = 0f;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensionsTMPText.DOScale((TMP_Text)(object)counter, 1f, 0.25f), (Ease)9);
		TweenSettingsExtensions.SetEase<TweenerCore<Color, Color, ColorOptions>>(ShortcutExtensionsTMPText.DOFade((TMP_Text)(object)counter, 1f, 0.25f), (Ease)9);
	}

	public void Win()
	{
		((Component)winGroup).gameObject.SetActive(true);
		winGroup.alpha = 0f;
		DOTweenModuleUI.DOFade(winGroup, 1f, 1f);
	}

	public void Lose()
	{
		((Component)loseGroup).gameObject.SetActive(true);
		loseGroup.alpha = 0f;
		DOTweenModuleUI.DOFade(loseGroup, 1f, 1f);
	}

	public void Disable()
	{
		((Component)counterGroup).gameObject.SetActive(false);
	}
}
