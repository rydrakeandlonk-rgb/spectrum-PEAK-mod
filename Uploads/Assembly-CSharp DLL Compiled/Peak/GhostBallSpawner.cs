using System.Linq;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class GhostBallSpawner : MonoBehaviourPunCallbacks
{
	public static GhostBallSpawner Instance;

	public float spawnOffset;

	public float spawnOffsetRandomization;

	public GhostBall currentGhostBall;

	public GhostBall ghostBallPrefab;

	public Vector2 timeBetweenSpawns;

	private float currentSpawnTime;

	private float tick;

	public Transform spawnHeightTransform;

	public Transform maxHeightTransform;

	public Transform chaseHeightTransform;

	public Transform spawnMaxDepthTransform;

	private bool spawned => (Object)(object)currentGhostBall != (Object)null;

	private void Awake()
	{
		Instance = this;
		currentSpawnTime = Random.Range(timeBetweenSpawns.x, timeBetweenSpawns.y);
	}

	private void Update()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			UpdateSpawning();
		}
	}

	public void ForceSpawnGhost()
	{
		tick = currentSpawnTime;
	}

	private bool IsValidTarget(Character c)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (c.data.fullyConscious && c.Center.y <= maxHeightTransform.position.y && c.Center.z <= spawnMaxDepthTransform.position.z - spawnOffset - spawnOffsetRandomization)
		{
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if (!((Object)(object)allCharacter == (Object)(object)c) && Vector3.Distance(c.Center + Vector3.forward, allCharacter.Center) < spawnOffsetRandomization + 5f)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public bool ValidTargetExists()
	{
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (IsValidTarget(allCharacter))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateSpawning()
	{
		if (spawned || RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_BigGhost) == 0 || !ValidTargetExists())
		{
			return;
		}
		tick += Time.deltaTime;
		if (tick >= currentSpawnTime)
		{
			if (SpawnBall())
			{
				currentSpawnTime = Random.Range(timeBetweenSpawns.x, timeBetweenSpawns.y);
				tick = 0f;
			}
			else
			{
				tick -= 5f;
			}
		}
	}

	private Character SelectTarget()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Character character = null;
		foreach (Character item in Character.AllCharacters.Where((Character c) => IsValidTarget(c)).ToList())
		{
			if ((Object)(object)character == (Object)null || item.Center.z > character.Center.z)
			{
				character = item;
			}
		}
		return character;
	}

	private Vector3 GetSpawn(Character target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return target.Center + Vector3.forward * spawnOffset + Util.ZeroY(Random.insideUnitSphere) * spawnOffsetRandomization;
	}

	private int GetSpawnWeight(Transform spawnPoint, Character target)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		if (((Component)spawnPoint).transform.position.z > target.Center.z)
		{
			num += 500;
			float num2 = Mathf.Abs(spawnPoint.position.x - target.Center.x);
			int num3 = Mathf.Max(0, Mathf.RoundToInt(100f - num2)) * 10;
			num += num3;
		}
		return num;
	}

	private bool SpawnBall()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Character character = SelectTarget();
		if ((Object)(object)character == (Object)null)
		{
			return false;
		}
		Vector3 spawn = GetSpawn(character);
		Vector3 val = new Vector3(spawn.x, spawnHeightTransform.position.y, spawn.z);
		currentGhostBall = PhotonNetwork.Instantiate(((Object)ghostBallPrefab).name, val, Quaternion.identity, (byte)0, (object[])null).GetComponent<GhostBall>();
		currentGhostBall.maxHeight = maxHeightTransform.position.y;
		currentGhostBall.chaseHeight = chaseHeightTransform.position.y;
		return true;
	}
}
