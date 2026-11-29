using UnityEngine.UI;

public class CustomOptionToggle : CustomOptionBase
{
	public RunSettings.SETTINGTYPE settingType;

	public Toggle toggle;

	private void Refresh()
	{
		toggle.SetIsOnWithoutNotify(RunSettings.GetValue(settingType, forceGetCustomValue: true) == 1);
	}

	private void OnEnable()
	{
		Refresh();
	}

	public override void OnClick()
	{
		base.OnClick();
		RunSettings.Increment(settingType);
		Refresh();
	}

	public override void RestoreDefault()
	{
		Refresh();
	}
}
