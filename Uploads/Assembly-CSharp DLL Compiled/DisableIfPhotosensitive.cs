using UnityEngine;
using Zorro.Settings;

public class DisableIfPhotosensitive : MonoBehaviour
{
	public GameObject objectToDisable;

	public GameObject objectToReplace;

	private void Start()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<PhotosensitiveSetting>()).Value == 1)
		{
			objectToDisable.SetActive(false);
			if (Object.op_Implicit((Object)(object)objectToReplace))
			{
				objectToReplace.SetActive(true);
			}
		}
	}
}
