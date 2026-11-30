using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Settings;
using Zorro.Settings.UI;
using Zorro.UI;

public class MainMenuFirstTimeSetupPage : UIPage, INavigationPage
{
	public EnumSettingUI MicSettingUI;

	public Button ContinueButton;

	public void Start()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		SettingsHandler instance = SettingsHandler.Instance;
		MicrophoneSetting setting = instance.GetSetting<MicrophoneSetting>();
		((SettingInputUICell)MicSettingUI).Setup((Setting)(object)setting, (ISettingHandler)(object)instance);
		((UnityEvent)ContinueButton.onClick).AddListener((UnityAction)ContinueClicked);
	}

	private void ContinueClicked()
	{
		base.pageHandler.TransistionToPage<MainMenuMainPage>();
	}

	public GameObject GetFirstSelectedGameObject()
	{
		return ((Component)MicSettingUI.dropdown).gameObject;
	}
}
