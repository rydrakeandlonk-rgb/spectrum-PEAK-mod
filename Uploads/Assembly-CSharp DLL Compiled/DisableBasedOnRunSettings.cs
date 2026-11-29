using System;
using UnityEngine;

public class DisableBasedOnRunSettings : MonoBehaviour
{
	public RunSettings.SETTINGTYPE disableIfSettingDisabled;

	private void OnEnable()
	{
		GlobalEvents.OnRunSettingsUpdated = (Action)Delegate.Combine(GlobalEvents.OnRunSettingsUpdated, new Action(UpdateEnabled));
	}

	private void OnDisable()
	{
		GlobalEvents.OnRunSettingsUpdated = (Action)Delegate.Remove(GlobalEvents.OnRunSettingsUpdated, new Action(UpdateEnabled));
	}

	private void Awake()
	{
		UpdateEnabled();
	}

	private void UpdateEnabled()
	{
		if (RunSettings.IsCustomRun && RunSettings.GetValue(disableIfSettingDisabled) == 0)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}
}
