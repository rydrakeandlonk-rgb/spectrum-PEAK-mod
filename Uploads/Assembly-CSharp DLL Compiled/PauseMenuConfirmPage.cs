using UnityEngine;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.UI;

public class PauseMenuConfirmPage : UIPage, INavigationPage
{
	public Button firstButton;

	public GameObject GetFirstSelectedGameObject()
	{
		return ((Component)firstButton).gameObject;
	}
}
