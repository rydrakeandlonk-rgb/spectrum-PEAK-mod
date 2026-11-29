using UnityEngine;
using Zorro.Settings;

public class BugPhobia : MonoBehaviour
{
	public GameObject[] defaultGameObjects;

	public GameObject[] bugPhobiaGameObjects;

	private BugPhobiaSetting setting;

	public BingBongAudioSwitch bbas;

	private void Start()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		setting = GameHandler.Instance.SettingsHandler.GetSetting<BugPhobiaSetting>();
		if (setting != null)
		{
			for (int i = 0; i < bugPhobiaGameObjects.Length; i++)
			{
				bugPhobiaGameObjects[i].SetActive((int)((EnumSetting<OffOnMode>)(object)setting).Value == 1);
			}
			for (int j = 0; j < defaultGameObjects.Length; j++)
			{
				defaultGameObjects[j].SetActive((int)((EnumSetting<OffOnMode>)(object)setting).Value != 1);
			}
			if (Object.op_Implicit((Object)(object)bbas))
			{
				bbas.Init();
			}
		}
	}
}
