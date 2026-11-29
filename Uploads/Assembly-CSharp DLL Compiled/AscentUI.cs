using TMPro;
using UnityEngine;
using Zorro.Core;

public class AscentUI : MonoBehaviour
{
	public TextMeshProUGUI text;

	private void Start()
	{
		int currentAscent = Ascents._currentAscent;
		if (RunSettings.IsCustomRun)
		{
			((TMP_Text)text).text = SingletonAsset<AscentData>.Instance.ascents[0].localizedTitle;
			return;
		}
		((TMP_Text)text).text = SingletonAsset<AscentData>.Instance.ascents[currentAscent + 2].localizedTitle;
		if (currentAscent == 0)
		{
			((TMP_Text)text).text = "";
		}
	}
}
