using UnityEngine;

namespace Peak;

public class SpawnZone : MonoBehaviour
{
	public void Start()
	{
		Object.Destroy((Object)(object)((Component)this).GetComponent<Collider>());
	}
}
