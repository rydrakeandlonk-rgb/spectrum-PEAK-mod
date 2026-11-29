using UnityEngine;

public class DestroyObject : MonoBehaviour
{
	public void DestroySelf()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
