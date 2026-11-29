using UnityEngine.UI;

public class CosmeticUnlockWindow : MenuWindow
{
	public Button continueButton;

	public new virtual Selectable objectToSelectOnOpen => (Selectable)(object)continueButton;
}
