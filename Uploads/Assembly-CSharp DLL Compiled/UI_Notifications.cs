using TMPro;
using UnityEngine;

public class UI_Notifications : MonoBehaviour
{
	public GameObject prefab;

	public void AddNotification(string text)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Transform child = ((Component)this).transform.GetChild(0);
		((TMP_Text)Object.Instantiate<GameObject>(prefab, child.position, child.rotation, child).GetComponentInChildren<TextMeshProUGUI>()).text = text;
	}
}
