using TMPro;
using UnityEngine;

public class AutoLocalizer : MonoBehaviour
{
	public string index;

	public bool toUpper;

	public void AutoLoc()
	{
		string text = ((Component)this).GetComponent<TMP_Text>().text;
		if (toUpper)
		{
			text = text.ToUpper();
		}
		if (text.Contains(',') || text.Contains('.'))
		{
			text = "\"" + text + "\"";
		}
		LocalizedText.AppendCSVLine(index + "," + text + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
		LocalizedText localizedText = ((Component)this).gameObject.AddComponent<LocalizedText>();
		localizedText.index = index;
		localizedText.DebugReload();
		Object.DestroyImmediate((Object)(object)this);
	}
}
