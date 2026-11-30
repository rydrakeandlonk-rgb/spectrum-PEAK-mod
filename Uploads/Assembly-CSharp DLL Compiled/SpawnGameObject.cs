using UnityEngine;

public class SpawnGameObject : MonoBehaviour
{
	public GameObject toSpawn;

	public void Go()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(toSpawn, ((Component)this).transform.position, ((Component)this).transform.rotation);
	}
}
