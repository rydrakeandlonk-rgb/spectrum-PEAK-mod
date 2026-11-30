using Photon.Pun;
using UnityEngine;

public class MushroomZombieSpawner : MonoBehaviour
{
	public MushroomZombie mushroomZombiePrefab;

	public MushroomZombie spawnedZombie;

	public const float SPAWN_CHANCE = 0.333f;

	public bool cullRandomly = true;

	private bool spawned;

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)ZombieManager.Instance))
		{
			ZombieManager.Instance.spawners.Remove(this);
		}
	}

	private void Start()
	{
		if (!Ascents.shouldSpawnZombie)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else if (cullRandomly && Random.Range(0f, 1f) > 0.333f)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else if (!ZombieManager.Instance.spawners.Contains(this))
		{
			ZombieManager.Instance.spawners.Add(this);
		}
	}

	public bool ReadyToSpawn()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)spawnedZombie != (Object)null)
		{
			return false;
		}
		if (spawned)
		{
			return false;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (Vector3.Distance(allCharacter.Center, ((Component)this).transform.position) <= mushroomZombiePrefab.distanceToEnable)
			{
				return true;
			}
		}
		return false;
	}

	public void Spawn()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient)
		{
			spawned = true;
			spawnedZombie = PhotonNetwork.Instantiate(((Object)((Component)mushroomZombiePrefab).gameObject).name, ((Component)this).transform.position, ((Component)this).transform.rotation, (byte)0, (object[])null).GetComponent<MushroomZombie>();
			spawnedZombie.spawner = this;
		}
	}
}
