using UnityEngine;
using Zorro.UI;

public class MainMenuPageSelector : UIPageHandlerStartPageSelector
{
	public MainMenuMainPage mainPage;

	public MainMenuFirstTimeSetupPage firstTimeSetupPage;

	public override UIPage GetStartPage()
	{
		string text = "FirstTimeStartup2";
		if (PlayerPrefs.HasKey(text))
		{
			return (UIPage)(object)mainPage;
		}
		PlayerPrefs.SetInt(text, 1);
		PlayerPrefs.Save();
		return (UIPage)(object)firstTimeSetupPage;
	}
}
