using UnityEngine;

public interface IValidationConstraint
{
	bool Muted { get; }

	bool Validate(GameObject spawnedProp, PropSpawner.SpawnData spawnData);
}
