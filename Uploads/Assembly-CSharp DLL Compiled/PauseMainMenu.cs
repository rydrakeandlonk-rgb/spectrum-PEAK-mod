using UnityEngine.Events;
using UnityEngine.UI;

public class PauseMainMenu : MenuWindow
{
	public MenuWindow mainMenu;

	public Button backButton;

	public override bool openOnStart => false;

	public override bool selectOnOpen => true;

	public override bool closeOnPause => true;

	public override bool closeOnUICancel => true;

	protected override void Initialize()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)backButton.onClick).AddListener((UnityAction)Close);
	}

	protected override void OnClose()
	{
		mainMenu.Open();
	}
}
