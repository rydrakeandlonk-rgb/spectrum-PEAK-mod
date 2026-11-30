using UnityEngine;

public class RemoveObject : MonoBehaviour
{
	public void DestroySelf()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
