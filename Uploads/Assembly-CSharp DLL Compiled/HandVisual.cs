using UnityEngine;

[DefaultExecutionOrder(-9999)]
[SelectionBase]
public class HandVisual : MonoBehaviour
{
	private void Awake()
	{
		((Component)((Component)this).transform.GetChild(0)).gameObject.SetActive(false);
	}
}
