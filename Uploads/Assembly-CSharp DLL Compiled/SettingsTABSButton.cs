using Peak.UI.SettingsMenu;
using UnityEngine;
using UnityEngine.UI;
using Zorro.UI;

public class SettingsTABSButton : TAB_Button
{
	public SettingsCategory category;

	public GameObject SelectedGraphic;

	public Color defaultColor;

	public Color selectedColor;

	private Image m_image;

	private void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		defaultColor = SettingsColors.TextDefaultColor;
		selectedColor = SettingsColors.TextSelectedColor;
		m_image = ((Component)this).GetComponentInChildren<Image>();
		if ((Object)(object)m_image != (Object)null)
		{
			((Graphic)m_image).color = SettingsColors.BoxColor;
		}
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Color val = (((TAB_Button)this).Selected ? selectedColor : defaultColor);
		((Graphic)base.text).color = Color.Lerp(((Graphic)base.text).color, val, Time.unscaledDeltaTime * 7f);
		SelectedGraphic.gameObject.SetActive(((TAB_Button)this).Selected);
	}
}
