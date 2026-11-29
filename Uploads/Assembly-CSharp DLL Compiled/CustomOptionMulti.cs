using UnityEngine;
using UnityEngine.UI;

public class CustomOptionMulti : CustomOptionBase
{
	public RunSettings.SETTINGTYPE settingType;

	public Button button;

	public LocalizedText buttonText;

	public LocalizedText label;

	public Image buttonImage;

	public Color offColor;

	public Color defaultColor;

	public Color adjustedColor;

	public CustomOptionTooltip tooltip;

	public string[] labels;

	private void Refresh()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		buttonText.SetIndex(labels[RunSettings.GetValue(settingType, forceGetCustomValue: true)].ToString());
		((Graphic)buttonImage).color = ((RunSettings.GetValue(settingType, forceGetCustomValue: true) == RunSettings.GetDefaultValue(settingType)) ? defaultColor : adjustedColor);
		if (Object.op_Implicit((Object)(object)tooltip))
		{
			tooltip.option = RunSettings.GetValue(settingType, forceGetCustomValue: true);
		}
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
		if (Object.op_Implicit((Object)(object)tooltip))
		{
			tooltip.ShowTooltip();
		}
	}

	public void Set()
	{
		label.SetIndex(settingType.ToString());
		((Object)((Component)this).gameObject).name = "Option_" + settingType;
	}

	public override void RestoreDefault()
	{
		Refresh();
	}
}
