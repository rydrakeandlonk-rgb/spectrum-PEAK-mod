using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.UI;

public class MainMenuSettingsPage : UIPage, IHaveParentPage, INavigationPage
{
	public SharedSettingsMenu SharedSettingsMenu;

	public Button backButton;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)backButton.onClick).AddListener((UnityAction)BackClicked);
	}

	private void BackClicked()
	{
		base.pageHandler.TransistionToPage<MainMenuMainPage>();
	}

	private void SaveSettings()
	{
	}

	public (UIPage, PageTransistion) GetParentPage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		return (base.pageHandler.GetPage<MainMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
	}

	public GameObject GetFirstSelectedGameObject()
	{
		GameObject defaultSelection = SharedSettingsMenu.GetDefaultSelection();
		if (Object.op_Implicit((Object)(object)defaultSelection))
		{
			return defaultSelection;
		}
		return ((Component)backButton).gameObject;
	}
}
