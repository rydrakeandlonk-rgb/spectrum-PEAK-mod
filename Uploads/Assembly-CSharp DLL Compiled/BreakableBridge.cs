using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using pworld.Scripts.Extensions;

public class BreakableBridge : OnNetworkStart
{
	private static readonly int JitterAmount = Shader.PropertyToID("_JitterAmount");

	private static readonly int BreakAmount = Shader.PropertyToID("_BreakAmount");

	private static readonly int AlphaClip = Shader.PropertyToID("_AlphaClip");

	public int maxPeople = 5;

	public SFX_Instance[] breakSfx;

	[Range(0f, 1f)]
	public float breakPoint = 0.4f;

	[Range(0f, 1f)]
	public float breakChance = 0.5f;

	public Vector3 axisMul = new Vector3(1f, 1f, 1f);

	public float shakeScale = 30f;

	public float fallTime = 5f;

	public float amount = 1f;

	public float startShakeDistance = 10f;

	public float startShakeAmount = 400f;

	public float climbingScreenShake = 240f;

	public float screenShakeTickTime = 0.2f;

	public bool debug;

	public bool isShaking;

	public float localTouchStamp;

	public int holdsPeople;

	public int peopleOnBridge;

	public Transform fullMesh;

	public ParticleSystem breakParticles;

	private readonly Dictionary<Character, float> peopleOnBridgeDict = new Dictionary<Character, float>();

	private PhotonView photonView;

	private Renderer rend;

	private AudioSource source;

	private JungleVine jungleVine;

	private List<Character> cachedPeopleOnBridgeList = new List<Character>();

	private float timeUntilBreak;

	private bool isBreaking;

	private bool isFallen;

	public bool LocalCharacterOnBridge => Time.time - localTouchStamp < 0.2f;

	private float DistanceToLocalPlayer
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Distance(Character.localCharacter.Center, ((Component)this).transform.position);
		}
	}

	private void Awake()
	{
		jungleVine = ((Component)this).GetComponent<JungleVine>();
		photonView = ((Component)this).GetComponent<PhotonView>();
		source = ((Component)this).GetComponent<AudioSource>();
		CollisionModifier[] componentsInChildren = ((Component)this).GetComponentsInChildren<CollisionModifier>();
		foreach (CollisionModifier obj in componentsInChildren)
		{
			obj.applyEffects = false;
			obj.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(obj.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnBridgeCollision));
		}
		rend = ((Component)this).GetComponentInChildren<Renderer>();
		rend.material.SetFloat(JitterAmount, 0f);
		rend.material.SetFloat(AlphaClip, 0.01f);
		if (holdsPeople == 0)
		{
			holdsPeople = 5;
		}
	}

	public override void NetworkStart()
	{
		holdsPeople = Random.Range(1, maxPeople);
		photonView.RPC("SyncHoldsPeopleRPC", (RpcTarget)0, new object[1] { holdsPeople });
	}

	private void Update()
	{
		if (isShaking)
		{
			AudioSource val = source;
			val.pitch += 0.1f * Time.deltaTime;
			AudioSource val2 = source;
			val2.volume += 0.1f * Time.deltaTime;
			((Behaviour)source).enabled = true;
		}
		if (photonView.IsMine && isBreaking && !isShaking && !isFallen)
		{
			timeUntilBreak -= Time.deltaTime;
			if (timeUntilBreak < 0f)
			{
				photonView.RPC("ShakeBridge_Rpc", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private void FixedUpdate()
	{
		peopleOnBridge = 0;
		if (peopleOnBridgeDict.Keys.Count <= 0)
		{
			return;
		}
		cachedPeopleOnBridgeList = peopleOnBridgeDict.Keys.ToList();
		foreach (Character cachedPeopleOnBridge in cachedPeopleOnBridgeList)
		{
			peopleOnBridgeDict[cachedPeopleOnBridge] += Time.deltaTime;
			if (peopleOnBridgeDict[cachedPeopleOnBridge] < 0.25f)
			{
				peopleOnBridge++;
			}
		}
	}

	private void OnDestroy()
	{
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (!PhotonNetwork.IsMasterClient && newPlayer != PhotonNetwork.LocalPlayer)
		{
			photonView.RPC("SyncHoldsPeopleRPC", newPlayer, new object[1] { holdsPeople });
		}
	}

	[PunRPC]
	public void SyncHoldsPeopleRPC(int holdsPeople)
	{
		this.holdsPeople = holdsPeople;
	}

	public void AddCollisionModifiers()
	{
		Collider[] componentsInChildren = ((Component)this).GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Component)componentsInChildren[i]).gameObject.AddComponent<CollisionModifier>();
		}
	}

	private void OnBridgeCollision(Character character, CollisionModifier collider, Collision collision, Bodypart bodypart)
	{
		if (isBreaking)
		{
			return;
		}
		if ((Object)(object)character == (Object)(object)Character.localCharacter)
		{
			localTouchStamp = Time.time;
		}
		if (photonView.IsMine)
		{
			if (!peopleOnBridgeDict.TryAdd(character, 0f))
			{
				peopleOnBridgeDict[character] = 0f;
			}
			if (peopleOnBridge >= holdsPeople && !isShaking && holdsPeople < peopleOnBridge)
			{
				isBreaking = true;
				timeUntilBreak = Random.Range(2.5f, 7.5f);
			}
		}
	}

	[PunRPC]
	private void ShakeBridge_Rpc()
	{
		isShaking = true;
		((Behaviour)source).enabled = true;
		source.Play();
		if (!isShaking)
		{
			source.volume = 0.125f;
		}
		if (DistanceToLocalPlayer < startShakeDistance)
		{
			GamefeelHandler.instance.AddPerlinShake(startShakeAmount);
		}
		((MonoBehaviour)this).StartCoroutine(RockShake());
		IEnumerator RockShake()
		{
			float duration = 0f;
			float timeUntilShake = 0f;
			rend.material.SetFloat(JitterAmount, 1f);
			while (duration < fallTime)
			{
				timeUntilShake -= Time.deltaTime;
				if (LocalCharacterOnBridge && timeUntilShake <= 0f)
				{
					GamefeelHandler.instance.AddPerlinShake(climbingScreenShake);
					timeUntilShake = screenShakeTickTime;
				}
				Vector3 val = Vector2.op_Implicit(Vector2.zero);
				val.x += Mathf.PerlinNoise1D(100f + duration * shakeScale) * axisMul.x;
				val.y += Mathf.PerlinNoise1D(10300f + duration * shakeScale) * axisMul.y;
				val.z += Mathf.PerlinNoise1D(1340f + duration * shakeScale) * axisMul.z;
				_ = val * amount;
				duration += Time.deltaTime;
				yield return null;
			}
			rend.material.SetFloat(JitterAmount, 0f);
			if (isShaking)
			{
				for (int i = 0; i < breakSfx.Length; i++)
				{
					breakSfx[i].Play(((Component)this).transform.position);
				}
			}
			isShaking = false;
			fullMesh.localPosition = ExtDataTypes.ToVec(0);
			source.volume = 0f;
			source.Stop();
			if (photonView.IsMine)
			{
				photonView.RPC("Fall_Rpc", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	[PunRPC]
	private void Fall_Rpc()
	{
		((MonoBehaviour)this).StartCoroutine(DestroyRoutine());
		IEnumerator DestroyRoutine()
		{
			isFallen = true;
			Object.DestroyImmediate((Object)(object)((Component)jungleVine.colliderRoot).gameObject);
			if ((Object)(object)breakParticles != (Object)null)
			{
				breakParticles.Play();
			}
			float normalizedTime = 0f;
			while (normalizedTime < 1f)
			{
				normalizedTime += Time.deltaTime * 0.7f;
				rend.material.SetFloat(BreakAmount, normalizedTime);
				yield return null;
			}
			yield return null;
		}
	}

	public BreakableBridge()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
