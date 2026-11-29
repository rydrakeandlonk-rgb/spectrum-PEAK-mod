using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;
using Zorro.Settings;

public class BeeSwarm : MonoBehaviourPun
{
	public int beehiveID;

	public Beehive beehive;

	[SerializeField]
	private float beehiveDangerTick;

	[SerializeField]
	private float beeDispersalTick;

	private float beehiveDangerTime;

	private Rigidbody rb;

	public Character currentAggroCharacter;

	public float defaultAggroDistance;

	public float hiveAggroDistance;

	public float deAggroDistance;

	public float maxHiveDistance;

	public float movementForce;

	public float movementForceAngry;

	public float beesAngerTimeHiveStolen = 8f;

	public float beesAngerTimeHiveDestroyed = 20f;

	public float beesDispersalTime = 6f;

	public float poisonOverTime;

	public float poisonOverTimeAngry;

	public StatusField stingerField;

	public ParticleSystem beeParticles;

	public Material bingBongMaterial;

	public ParticleSystemForceField beeForceField;

	private Vector3 lastSawBeehivePosition;

	private float currentHiveDistance;

	private float currentLastSawHiveDistance;

	public bool beesAngry;

	public AudioSource beeIdleLoop;

	public AudioSource beeAngryLoop;

	private BugPhobiaSetting setting;

	private bool hiveDestroyed;

	private bool dispersing;

	private bool canSeeHive => currentHiveDistance <= maxHiveDistance;

	protected void Awake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		rb = ((Component)this).GetComponent<Rigidbody>();
		lastSawBeehivePosition = ((Component)this).transform.position;
	}

	private void Start()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		setting = GameHandler.Instance.SettingsHandler.GetSetting<BugPhobiaSetting>();
		if (setting != null && (int)((EnumSetting<OffOnMode>)(object)setting).Value == 1)
		{
			((Renderer)((Component)beeParticles).GetComponent<ParticleSystemRenderer>()).material = bingBongMaterial;
		}
	}

	public void SetBeehive(Beehive hive)
	{
		beehiveID = hive.instanceID;
		beehive = hive;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, defaultAggroDistance);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, hiveAggroDistance);
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(((Component)this).transform.position, deAggroDistance);
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(((Component)this).transform.position, maxHiveDistance);
	}

	private void Update()
	{
		if (dispersing || !PhotonNetwork.InRoom)
		{
			return;
		}
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			bool flag = beehiveDangerTick > 0f;
			if (beesAngry != flag)
			{
				((MonoBehaviourPun)this).photonView.RPC("SetBeesAngryRPC", (RpcTarget)3, new object[1] { flag });
			}
		}
		stingerField.statusAmountPerSecond = (beesAngry ? poisonOverTimeAngry : poisonOverTime);
		if ((Object)(object)beehive == (Object)null)
		{
			TryGetBeehive();
		}
		UpdateAggro();
		if (((MonoBehaviourPun)this).photonView.IsMine && beesAngry)
		{
			beehiveDangerTick = Mathf.Max(beehiveDangerTick - Time.deltaTime, 0f);
		}
	}

	[PunRPC]
	public void SetBeesAngryRPC(bool angry)
	{
		beesAngry = angry;
	}

	private void FixedUpdate()
	{
		if (PhotonNetwork.InRoom)
		{
			UpdateBeehavior();
		}
	}

	private void UpdateBeehavior()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			Vector3 position = ((Component)this).transform.position;
			currentHiveDistance = (((Object)(object)beehive == (Object)null) ? float.MaxValue : Vector3.Distance(((Component)beehive).transform.position, position));
			currentLastSawHiveDistance = Vector3.Distance(lastSawBeehivePosition, position);
			Vector3 val2;
			if ((Object)(object)currentAggroCharacter == (Object)null)
			{
				Rigidbody val = rb;
				val2 = lastSawBeehivePosition - position;
				val.AddForce(val2.normalized * (movementForce * Time.fixedDeltaTime), (ForceMode)5);
				UpdateDisperse();
				beeAngryLoop.volume = Mathf.Lerp(beeAngryLoop.volume, 0f, Time.deltaTime * 2f);
				beeIdleLoop.volume = Mathf.Lerp(beeIdleLoop.volume, 0.75f, Time.deltaTime * 2f);
			}
			else
			{
				float num = (beesAngry ? movementForceAngry : movementForce);
				Rigidbody val3 = rb;
				val2 = currentAggroCharacter.Center - position;
				val3.AddForce(val2.normalized * (num * Time.fixedDeltaTime), (ForceMode)5);
				beeAngryLoop.volume = Mathf.Lerp(beeAngryLoop.volume, 0.75f, Time.deltaTime * 2f);
				beeIdleLoop.volume = Mathf.Lerp(beeIdleLoop.volume, 0f, Time.deltaTime * 2f);
			}
		}
	}

	private void UpdateDisperse()
	{
		if ((Object)(object)currentAggroCharacter == (Object)null && !canSeeHive)
		{
			beeDispersalTick += Time.fixedDeltaTime;
			if (beeDispersalTick >= beesDispersalTime)
			{
				Disperse();
			}
		}
		else
		{
			beeDispersalTick = 0f;
		}
	}

	private void GetAngry(float time)
	{
		beehiveDangerTick = time;
	}

	public void HiveDestroyed(Vector3 atPosition)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(((Component)this).transform.position, atPosition) <= hiveAggroDistance)
		{
			hiveDestroyed = true;
			lastSawBeehivePosition = atPosition;
			GetAngry(beesAngerTimeHiveDestroyed);
		}
	}

	private void Disperse()
	{
		((MonoBehaviourPun)this).photonView.RPC("DisperseRPC", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void DisperseRPC()
	{
		dispersing = true;
		((MonoBehaviour)this).StartCoroutine(DisperseRoutine());
	}

	private IEnumerator DisperseRoutine()
	{
		float tick = 0f;
		if (Object.op_Implicit((Object)(object)stingerField))
		{
			Object.Destroy((Object)(object)((Component)stingerField).gameObject);
		}
		while (tick < 1f)
		{
			EmissionModule emission = beeParticles.emission;
			emission.rateOverTimeMultiplier = Mathf.Max(emission.rateOverTimeMultiplier - Time.deltaTime, 0f);
			MinMaxCurve gravity = beeForceField.gravity;
			float num = Mathf.Max(gravity.constantMin - Time.deltaTime, 0f);
			gravity = beeForceField.gravity;
			float num2 = Mathf.Max(gravity.constantMax - Time.deltaTime, 0f);
			beeForceField.gravity = new MinMaxCurve(num, num2);
			tick += Time.deltaTime;
			yield return null;
		}
		while (tick < 4f)
		{
			tick += Time.deltaTime;
			yield return null;
		}
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	private void UpdateAggro()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		TryDeAggro();
		if ((Object)(object)beehive != (Object)null && canSeeHive)
		{
			lastSawBeehivePosition = ((Component)beehive).transform.position;
			if ((Object)(object)beehive.item.holderCharacter != (Object)null)
			{
				beehiveDangerTick = beesAngerTimeHiveStolen;
				currentAggroCharacter = beehive.item.holderCharacter;
				return;
			}
		}
		if (!((Object)(object)currentAggroCharacter == (Object)null))
		{
			return;
		}
		float num = float.MaxValue;
		Character character = null;
		if ((Object)(object)beehive != (Object)null && currentLastSawHiveDistance > maxHiveDistance - hiveAggroDistance)
		{
			return;
		}
		float num2 = (beesAngry ? hiveAggroDistance : defaultAggroDistance);
		for (int i = 0; i < Character.AllCharacters.Count; i++)
		{
			Character character2 = Character.AllCharacters[i];
			float num3 = Vector3.Distance(character2.Center, ((Component)this).transform.position);
			if (character2.data.fullyConscious && num3 < num2 && num3 < num)
			{
				num = num3;
				character = character2;
			}
		}
		currentAggroCharacter = character;
	}

	private void TryDeAggro()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)currentAggroCharacter))
		{
			return;
		}
		if (!currentAggroCharacter.data.fullyConscious)
		{
			currentAggroCharacter = null;
			return;
		}
		if (!hiveDestroyed && currentLastSawHiveDistance > maxHiveDistance)
		{
			currentAggroCharacter = null;
			return;
		}
		float num = Vector3.Distance(currentAggroCharacter.Center, ((Component)this).transform.position);
		float num2 = (beesAngry ? hiveAggroDistance : deAggroDistance);
		if (num > num2)
		{
			currentAggroCharacter = null;
		}
	}

	private void TryGetBeehive()
	{
		Beehive beehive = Beehive.GetBeehive(beehiveID);
		if ((Object)(object)beehive != (Object)null)
		{
			this.beehive = beehive;
			beehive.currentBees = this;
		}
	}
}
