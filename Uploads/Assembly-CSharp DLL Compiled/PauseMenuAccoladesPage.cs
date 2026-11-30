using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.UI;

public class PauseMenuAccoladesPage : UIPage, IHaveParentPage, INavigationPage
{
	public Button firstBadge;

	public Button backButton;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)backButton.onClick).AddListener((UnityAction)BackClicked);
	}

	private void BackClicked()
	{
		base.pageHandler.TransistionToPage<PauseMenuMainPage>();
	}

	public (UIPage, PageTransistion) GetParentPage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		return (base.pageHandler.GetPage<PauseMenuMainPage>(), (PageTransistion)new SetActivePageTransistion());
	}

	public GameObject GetFirstSelectedGameObject()
	{
		return ((Component)firstBadge).gameObject;
	}
}
