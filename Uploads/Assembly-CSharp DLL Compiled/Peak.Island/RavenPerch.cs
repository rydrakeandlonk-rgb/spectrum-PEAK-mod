using Peak.Network;
using Photon.Pun;
using UnityEngine;

namespace Peak.Island;

public class RavenPerch : MonoBehaviour, ILevelGenFinalizer
{
	[SerializeField]
	[Range(0f, 1f)]
	private float dummyRavenSpawnChance = 0.1f;

	[SerializeField]
	private float ambienceRavenSpookDistance = 5f;

	[SerializeField]
	private bool ambienceOnly;

	[SerializeField]
	private float ambienceRespawnCooldown = 10f;

	[SerializeField]
	private VoiceThief voiceThiefPrefab;

	[SerializeField]
	private bool isAmbiencePerch;

	[SerializeField]
	private VoiceThief perchedRaven;

	private bool _blockSpawns;

	private float _timeRavenLastFled;

	public VoiceThief PerchedRaven => perchedRaven;

	public bool IsOccupied => (Object)(object)PerchedRaven != (Object)null;

	public bool CanSpawnVoiceStealRavens
	{
		get
		{
			if (!ambienceOnly && !SpawnsBlocked)
			{
				if (IsOccupied)
				{
					return !PerchedRaven.IsAssigned;
				}
				return true;
			}
			return false;
		}
	}

	public bool SpawnsBlocked
	{
		get
		{
			return _blockSpawns;
		}
		set
		{
			_blockSpawns = value;
			if (value && NetCode.Session.IsHost && IsOccupied && !PerchedRaven.IsLeaving)
			{
				PerchedRaven.FlyAway();
			}
		}
	}

	private void Start()
	{
		if ((Object)(object)perchedRaven != (Object)null)
		{
			Perch(perchedRaven);
		}
	}

	private void Update()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (!NetCode.Session.IsHost)
		{
			return;
		}
		bool flag = IsOccupied && !PerchedRaven.IsAssigned && !PerchedRaven.IsLeaving;
		bool flag2 = !IsOccupied && isAmbiencePerch && !SpawnsBlocked && Time.time - _timeRavenLastFled > ambienceRespawnCooldown;
		if (!flag && !flag2)
		{
			return;
		}
		Vector3 position = ((Component)this).transform.position;
		bool flag3 = true;
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			float num = Vector3.Distance(position, allPlayerCharacter.Center);
			if (flag && num < ambienceRavenSpookDistance && allPlayerCharacter.data.fullyConscious && !allPlayerCharacter.warping)
			{
				PerchedRaven.FlyAway();
				return;
			}
			if (!flag2)
			{
				continue;
			}
			if (num < 30f)
			{
				flag2 = false;
				continue;
			}
			if (num < 200f)
			{
				flag3 = false;
			}
			if (!(num > 80f) && Vector3.Angle(((Component)this).transform.position - allPlayerCharacter.Center, allPlayerCharacter.data.lookDirection_Flat) < 120f)
			{
				flag2 = false;
			}
		}
		if (flag2 && !flag3)
		{
			SpawnAmbienceRaven();
		}
	}

	public VoiceThief SpawnOrGetPerchedRaven()
	{
		if (!IsOccupied)
		{
			SpawnNewRaven();
		}
		return PerchedRaven;
	}

	private void SpawnNewRaven()
	{
		if (NetCode.Session.IsHost && !IsOccupied)
		{
			Perch(NetworkInstantiate());
		}
	}

	private VoiceThief NetworkInstantiate()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return PhotonNetwork.Instantiate(((Object)voiceThiefPrefab).name, ((Component)this).transform.position, ((Component)this).transform.rotation, (byte)0, (object[])null).GetComponent<VoiceThief>();
	}

	private void ResetLossyScale(Transform tf)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		tf.parent = null;
		tf.localScale = Vector3.one;
		tf.parent = ((Component)this).transform;
	}

	private VoiceThief MapGenInstantiate()
	{
		return null;
	}

	public void Perch(VoiceThief raven)
	{
		if (IsOccupied && (Object)(object)PerchedRaven != (Object)(object)raven)
		{
			PerchedRaven.FlewAway -= OnPerchedRavenLeft;
			PerchedRaven.FlyAway();
		}
		perchedRaven = raven;
		raven.FlewAway += OnPerchedRavenLeft;
	}

	private void OnPerchedRavenLeft(VoiceThief raven)
	{
		_timeRavenLastFled = Time.time;
		if (Application.isPlaying)
		{
			if (!((Object)(object)raven != (Object)(object)PerchedRaven))
			{
				perchedRaven = null;
			}
			raven.FlewAway -= OnPerchedRavenLeft;
		}
	}

	private void SpawnAmbienceRaven()
	{
		if (Application.isPlaying && NetCode.Session.IsHost)
		{
			Perch(NetworkInstantiate());
		}
	}

	public void OnLevelGenFinished()
	{
		isAmbiencePerch = Random.value < dummyRavenSpawnChance;
	}
}
