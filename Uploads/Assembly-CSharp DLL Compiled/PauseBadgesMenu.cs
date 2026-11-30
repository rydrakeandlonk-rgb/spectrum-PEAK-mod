using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zorro.Core;

public class PauseBadgesMenu : MonoBehaviour
{
	public Image badgeSashImage;

	public TMP_Text scoutTitleText;

	public AscentData ascentData;

	public TMP_Text peaksSummitedText;

	public Image galaxySash;

	private void OnEnable()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.TimesPeaked, out var value))
		{
			num = value;
		}
		((Component)galaxySash).gameObject.SetActive(Singleton<AchievementManager>.Instance.GetMaxAscent() == 9);
		peaksSummitedText.text = LocalizedText.GetText("PEAKSSUMMITTTED").Replace("#", num.ToString() ?? "");
		scoutTitleText.text = ascentData.ascents[Singleton<AchievementManager>.Instance.GetMaxAscent() + 1].localizedReward;
		((Graphic)badgeSashImage).color = ascentData.ascents[Singleton<AchievementManager>.Instance.GetMaxAscent() + 1].color;
	}
}
