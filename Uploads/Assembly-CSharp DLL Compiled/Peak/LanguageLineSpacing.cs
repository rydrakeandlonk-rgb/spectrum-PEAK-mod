using TMPro;
using UnityEngine;

namespace Peak;

public class LanguageLineSpacing : MonoBehaviour
{
	public int lineSpacing = 35;

	public TMP_Text text;

	private void OnEnable()
	{
		if (LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.Japanese || LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.Korean || LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.SimplifiedChinese || LocalizedText.CURRENT_LANGUAGE == LocalizedText.Language.TraditionalChinese)
		{
			text.lineSpacing = lineSpacing;
		}
	}
}
