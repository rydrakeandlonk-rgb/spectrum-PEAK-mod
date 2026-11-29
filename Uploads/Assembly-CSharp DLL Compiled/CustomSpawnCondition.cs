using UnityEngine;

public abstract class CustomSpawnCondition : MonoBehaviour
{
	public abstract bool CheckCondition(PropSpawner.SpawnData data);
}
