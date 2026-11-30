using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zorro.Settings;
using Zorro.UI;

public class SharedSettingsMenu : MonoBehaviour
{
	[SerializeField]
	private SettingsTABS m_tabs;

	public GameObject m_settingsCellPrefab;

	public Transform m_settingsContentParent;

	private List<IExposedSetting> settings;

	private readonly List<SettingsUICell> m_spawnedCells = new List<SettingsUICell>();

	private Coroutine m_fadeInCoroutine;

	private void OnEnable()
	{
		RefreshSettings();
		if ((Object)(object)((TABS<SettingsTABSButton>)m_tabs).selectedButton != (Object)null)
		{
			((TABS<SettingsTABSButton>)m_tabs).Select(((TABS<SettingsTABSButton>)m_tabs).selectedButton);
		}
	}

	private void RefreshSettings()
	{
		if ((Object)(object)GameHandler.Instance != (Object)null)
		{
			settings = ISettingsHandlerExtensions.GetSettingsThatImplements<IExposedSetting>((ISettingHandler)(object)GameHandler.Instance.SettingsHandler);
		}
	}

	public void ShowSettings(SettingsCategory category)
	{
		if (m_fadeInCoroutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_fadeInCoroutine);
			m_fadeInCoroutine = null;
		}
		foreach (SettingsUICell spawnedCell in m_spawnedCells)
		{
			Object.Destroy((Object)(object)((Component)spawnedCell).gameObject);
		}
		m_spawnedCells.Clear();
		RefreshSettings();
		foreach (IExposedSetting item in settings.Where((IExposedSetting setting) => setting.GetCategory() == category.ToString()).Where((IExposedSetting setting) =>
		{
			_ = setting is IConditionalSetting;
			return true;
		}))
		{
			SettingsUICell component = Object.Instantiate<GameObject>(m_settingsCellPrefab, m_settingsContentParent).GetComponent<SettingsUICell>();
			if (item is IConditionalSetting conditionalSetting && !conditionalSetting.ShouldShow())
			{
				component.ShouldntShow();
			}
			m_spawnedCells.Add(component);
			component.Setup<Setting>((Setting)(object)((item is Setting) ? item : null));
		}
		m_fadeInCoroutine = ((MonoBehaviour)this).StartCoroutine(FadeInCells());
	}

	private IEnumerator FadeInCells()
	{
		int i = 0;
		foreach (SettingsUICell spawnedCell in m_spawnedCells)
		{
			spawnedCell.FadeIn();
			yield return (object)new WaitForSecondsRealtime(0.05f);
			i++;
		}
		m_fadeInCoroutine = null;
	}

	public GameObject GetDefaultSelection()
	{
		foreach (SettingsUICell spawnedCell in m_spawnedCells)
		{
			if (((Component)spawnedCell).gameObject.activeSelf)
			{
				GameObject selectable = spawnedCell.GetSelectable();
				if (Object.op_Implicit((Object)(object)selectable))
				{
					return selectable;
				}
			}
		}
		return null;
	}
}
