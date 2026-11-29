using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class LoadingScreenAnimation : MonoBehaviour
{
	public Image barFill;

	public Transform planeRotation;

	public TMP_Text loadingText;

	[Range(0f, 1f)]
	public float fillAmount;

	public Vector2 barFillMinMax;

	public Vector2 planeRotationMinMax;

	private string loadingString;

	private float defaultLoadingStringLength = 50f;

	public float maxFill;

	private void Start()
	{
		string text = LocalizedText.GetText("LOADING");
		if (LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.SimplifiedChinese)
		{
			loadingString = text + "..." + text + "..." + text + "..." + text + "...";
			defaultLoadingStringLength = loadingString.Length;
		}
		else if (LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.Korean || LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.Japanese)
		{
			loadingString = text + "..." + text + "..." + text + "...";
			defaultLoadingStringLength = loadingString.Length;
		}
		else
		{
			loadingString = text + "..." + text + "..." + text + "..." + text + "..." + text + "...";
			defaultLoadingStringLength = 50f;
		}
	}

	private void Update()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		barFill.fillAmount = Mathf.Lerp(barFillMinMax.x, barFillMinMax.y, fillAmount);
		planeRotation.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(planeRotationMinMax.x, planeRotationMinMax.y, fillAmount));
		loadingText.text = loadingString.Substring(0, Mathf.RoundToInt(defaultLoadingStringLength * fillAmount));
	}
}
