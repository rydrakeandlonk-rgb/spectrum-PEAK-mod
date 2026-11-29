using UnityEngine;
using Zorro.Settings;

public class DebugDisableBasedOnSetting<T> : MonoBehaviour where T : OffOnSetting
{
	public GameObject target;

	private T settings;

	private void Update()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		if (settings == null && (Object)(object)GameHandler.Instance != (Object)null)
		{
			settings = GameHandler.Instance.SettingsHandler.GetSetting<T>();
		}
		if (settings != null)
		{
			target.SetActive((int)((EnumSetting<OffOnMode>)settings).Value == 0);
		}
	}
}
