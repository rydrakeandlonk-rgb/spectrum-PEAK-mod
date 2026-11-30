using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class ZombieManager : MonoBehaviourPunCallbacks
{
	private static ZombieManager _instance;

	public List<MushroomZombie> zombies = new List<MushroomZombie>();

	public List<MushroomZombieSpawner> spawners = new List<MushroomZombieSpawner>();

	public int maxActiveZombies;

	public static ZombieManager Instance
	{
		get
		{
			if ((Object)(object)GameUtils.instance == (Object)null)
			{
				return null;
			}
			if ((Object)(object)_instance == (Object)null)
			{
				_instance = ((Component)GameUtils.instance).GetComponent<ZombieManager>();
				if ((Object)(object)_instance == (Object)null)
				{
					_instance = ((Component)GameUtils.instance).gameObject.AddComponent<ZombieManager>();
				}
			}
			return _instance;
		}
	}

	public void Update()
	{
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		for (int num = zombies.Count - 1; num >= 0; num--)
		{
			MushroomZombie mushroomZombie = zombies[num];
			if (mushroomZombie.ReadyToDisable())
			{
				mushroomZombie.DestroyZombie();
				return;
			}
		}
		if (zombies.Count >= maxActiveZombies)
		{
			return;
		}
		for (int num2 = spawners.Count - 1; num2 >= 0; num2--)
		{
			MushroomZombieSpawner mushroomZombieSpawner = spawners[num2];
			if (mushroomZombieSpawner.ReadyToSpawn())
			{
				mushroomZombieSpawner.Spawn();
				break;
			}
		}
	}

	[PunRPC]
	private void RPC_EnableZombie(int zombieID)
	{
		MushroomZombie component = ((Component)PhotonNetwork.GetPhotonView(zombieID)).GetComponent<MushroomZombie>();
		if (Object.op_Implicit((Object)(object)component))
		{
			((MonoBehaviour)this).StartCoroutine(EnableZombie(component));
		}
	}

	private IEnumerator EnableZombie(MushroomZombie zombie)
	{
		yield return null;
		if (Object.op_Implicit((Object)(object)zombie))
		{
			zombie.character.Start();
			zombie.StartSleeping();
			((MonoBehaviour)zombie).StartCoroutine(zombie.RevealZombie());
		}
	}

	public void RegisterZombie(MushroomZombie zombie)
	{
		if (!zombies.Contains(zombie))
		{
			zombies.Add(zombie);
		}
	}

	public void DeRegisterZombie(MushroomZombie zombie)
	{
		zombies.Remove(zombie);
	}
}
