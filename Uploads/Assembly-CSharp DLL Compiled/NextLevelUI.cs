using TMPro;
using UnityEngine;

public class NextLevelUI : MonoBehaviour
{
	public TextMeshProUGUI timer;

	private NextLevelService nextLevelService;

	private void Start()
	{
		nextLevelService = GameHandler.GetService<NextLevelService>();
	}

	private void Update()
	{
		if (nextLevelService.Data.IsSome)
		{
			((TMP_Text)timer).text = ParseSeconds(nextLevelService.Data.Value.SecondsLeft);
		}
		else
		{
			((TMP_Text)timer).text = ParseSeconds(nextLevelService.SecondsLeftFallback);
		}
	}

	public string ParseSeconds(int seconds)
	{
		if (seconds < 0)
		{
			return "-- -- --";
		}
		int num = Mathf.FloorToInt((float)seconds / 3600f);
		int num2 = Mathf.FloorToInt((float)(seconds - num * 3600) / 60f);
		float num3 = seconds - (num * 3600 + num2 * 60);
		return $"{num}h {num2}m {num3}s";
	}
}
