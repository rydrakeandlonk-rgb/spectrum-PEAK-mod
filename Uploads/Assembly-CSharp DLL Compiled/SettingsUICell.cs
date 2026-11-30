using Peak.UI.SettingsMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zorro.Settings;

public class SettingsUICell : MonoBehaviour
{
	public Transform m_settingsContentParent;

	public TextMeshProUGUI m_text;

	public LocalizedText localizedText;

	public GameObject onlyOnMainMenu;

	private bool m_fadeIn;

	private CanvasGroup m_canvasGroup;

	private Image m_image;

	public SFX_Instance fadeInSFX;

	private bool disable;

	public void Setup<T>(T setting) where T : Setting
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		m_canvasGroup = ((Component)this).GetComponent<CanvasGroup>();
		m_canvasGroup.alpha = 0f;
		IExposedSetting val = (IExposedSetting)((((object)setting) is IExposedSetting) ? ((object)setting) : null);
		if (val != null)
		{
			localizedText.SetIndex(val.GetDisplayName());
		}
		SettingInputUICell component = Object.Instantiate<GameObject>(((Setting)setting).GetSettingUICell(), m_settingsContentParent).GetComponent<SettingInputUICell>();
		component.disable = disable;
		if (disable)
		{
			onlyOnMainMenu.SetActive(true);
		}
		component.Setup((Setting)(object)setting, (ISettingHandler)(object)GameHandler.Instance.SettingsHandler);
		m_image = ((Component)this).GetComponentInChildren<Image>();
		if ((Object)(object)m_image != (Object)null)
		{
			((Graphic)m_image).color = SettingsColors.BoxColor;
		}
	}

	public void FadeIn()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		m_fadeIn = true;
		if (Object.op_Implicit((Object)(object)fadeInSFX))
		{
			fadeInSFX.Play();
		}
	}

	private void Update()
	{
		if (m_fadeIn)
		{
			m_canvasGroup.alpha = Mathf.Lerp(m_canvasGroup.alpha, 1f, Time.unscaledDeltaTime * 10f);
		}
	}

	public GameObject GetSelectable()
	{
		Button componentInChildren = ((Component)m_settingsContentParent).GetComponentInChildren<Button>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			return ((Component)componentInChildren).gameObject;
		}
		Slider componentInChildren2 = ((Component)m_settingsContentParent).GetComponentInChildren<Slider>();
		if ((Object)(object)componentInChildren2 != (Object)null)
		{
			return ((Component)componentInChildren2).gameObject;
		}
		TMP_Dropdown componentInChildren3 = ((Component)m_settingsContentParent).GetComponentInChildren<TMP_Dropdown>();
		if ((Object)(object)componentInChildren3 != (Object)null)
		{
			return ((Component)componentInChildren3).gameObject;
		}
		return null;
	}

	public void ShouldntShow()
	{
		disable = true;
	}
}
