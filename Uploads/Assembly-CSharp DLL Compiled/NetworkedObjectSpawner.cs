using Photon.Pun;
using UnityEngine;

public class NetworkedObjectSpawner : MonoBehaviour
{
	public GameObject objToSpawn;

	public float minRate = 3f;

	public float maxRate = 6f;

	public float randomPow = 2f;

	public Vector3 spawnOffset;

	private float untilNext;

	private void Start()
	{
		SetCounter();
	}

	private void SetCounter()
	{
		untilNext = Mathf.Lerp(minRate, maxRate, Mathf.Pow(Random.value, randomPow));
	}

	private void Update()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			untilNext -= Time.deltaTime;
			if (untilNext < 0f)
			{
				SetCounter();
				SpawnObject();
			}
		}
	}

	private void SpawnObject()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PhotonNetwork.Instantiate(((Object)objToSpawn).name, ((Component)this).transform.position + spawnOffset, ((Component)this).transform.rotation, (byte)0, (object[])null);
	}
}
