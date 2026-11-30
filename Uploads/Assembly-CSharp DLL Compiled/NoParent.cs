using UnityEngine;

public class NoParent : MonoBehaviour
{
	private void Start()
	{
		((Component)this).transform.parent = null;
	}
}
