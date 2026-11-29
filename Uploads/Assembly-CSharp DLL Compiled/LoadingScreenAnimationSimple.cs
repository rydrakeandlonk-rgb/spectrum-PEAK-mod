using System.Collections;
using TMPro;
using UnityEngine;

public class LoadingScreenAnimationSimple : MonoBehaviour
{
	public float yieldTime = 1f;

	public TMP_Text loading;

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(AnimateRoutine());
	}

	private IEnumerator AnimateRoutine()
	{
		float dots = 0f;
		while (true)
		{
			yield return (object)new WaitForSeconds(yieldTime);
			if (dots == 0f)
			{
				loading.text = LocalizedText.GetText("LOADING");
			}
			else if (dots == 1f)
			{
				loading.text = LocalizedText.GetText("LOADING") + ".";
			}
			else if (dots == 2f)
			{
				loading.text = LocalizedText.GetText("LOADING") + "..";
			}
			else if (dots == 3f)
			{
				loading.text = LocalizedText.GetText("LOADING") + "...";
			}
			dots++;
			if (dots > 3f)
			{
				dots = 0f;
			}
		}
	}
}
