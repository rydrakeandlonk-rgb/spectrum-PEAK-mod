using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
	public float time = 3f;

	private void Start()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject, time);
	}
}
