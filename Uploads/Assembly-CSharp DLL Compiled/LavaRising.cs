using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using Zorro.PhotonUtility;

public class LavaRising : MonoBehaviourPunCallbacks
{
	public enum RisingFieldType
	{
		Lava,
		Gloom,
		VoidGhosts
	}

	public Rigidbody lava;

	public Transform topTransform;

	public Transform heightMinimumTransform;

	public float initialWaitTime = 1f;

	public bool waitForEvent;

	public float travelTime = 60f;

	public Segment requiredSegment;

	public static List<LavaRising> ALL_LAVA = new List<LavaRising>();

	private float _secondsWaitedToStart;

	public GameObject fogPlane;

	private float gloomAmount;

	public bool debug;

	public float debugInitialWaitTime = 1f;

	public float debugTravelTime = 60f;

	private bool shownLavaRisingMessage;

	private ListenerHandle debugCommandHandle;

	private float syncTime;

	[SerializeField]
	private float startHeight;

	public RisingFieldType risingFieldType;

	public float timeTraveled { get; set; }

	public bool started { get; set; }

	public bool ended { get; set; }

	public float secondsWaitedToStart
	{
		get
		{
			return _secondsWaitedToStart;
		}
		set
		{
			if (value != _secondsWaitedToStart)
			{
				_secondsWaitedToStart = value;
			}
		}
	}

	private bool isGloom => risingFieldType == RisingFieldType.Gloom;

	private void OnEnable()
	{
		ALL_LAVA.Add(this);
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Combine(GlobalEvents.OnSoulFreed, new Action<int>(TestSoul));
	}

	private void OnDisable()
	{
		ALL_LAVA.Remove(this);
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Remove(GlobalEvents.OnSoulFreed, new Action<int>(TestSoul));
	}

	public void DebugSegment()
	{
		Debug.Log((object)$"{requiredSegment} : {Singleton<MapHandler>.Instance.GetCurrentSegment()}");
	}

	public static bool LavaActive(Segment segment)
	{
		foreach (LavaRising item in ALL_LAVA)
		{
			if (item.requiredSegment == segment && item.started)
			{
				return true;
			}
		}
		return false;
	}

	protected void Awake()
	{
		if (debug)
		{
			initialWaitTime = debugInitialWaitTime;
			travelTime = debugTravelTime;
		}
	}

	private void Start()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)fogPlane != (Object)null)
		{
			fogPlane.SetActive(false);
		}
		startHeight = ((Component)lava).transform.position.y;
	}

	public void OnDestroy()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CustomCommands<CustomCommandType>.UnregisterListener(debugCommandHandle);
	}

	private void Update()
	{
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		if (isGloom)
		{
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_TheGloomRises) == 0)
			{
				((Behaviour)this).enabled = false;
				return;
			}
		}
		else if (risingFieldType == RisingFieldType.Lava && RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_TheLavaRises) == 0)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		if (PhotonNetwork.IsMasterClient && Singleton<MapHandler>.Instance.GetCurrentSegment() == requiredSegment)
		{
			bool flag = false;
			syncTime += Time.deltaTime;
			if (!started && secondsWaitedToStart <= 0f && Ascents.fogEnabled && ReadyToStart())
			{
				StartWaiting();
			}
			if (!started && secondsWaitedToStart > 0f)
			{
				if (!isGloom || ReadyToStart())
				{
					secondsWaitedToStart += Time.deltaTime;
				}
				if (secondsWaitedToStart > initialWaitTime && Ascents.fogEnabled)
				{
					flag = true;
					started = true;
				}
			}
			if (syncTime > 15f)
			{
				syncTime = 0f;
				flag = true;
			}
			if (flag)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_SyncLava", (RpcTarget)1, new object[4] { started, ended, timeTraveled, secondsWaitedToStart });
			}
		}
		if (!started || ended)
		{
			return;
		}
		if (!shownLavaRisingMessage)
		{
			if (isGloom)
			{
				GUIManager.instance.TheGloomRises();
				GamefeelHandler.instance.AddPerlinShake(5f, 3f);
			}
			else if (risingFieldType == RisingFieldType.Lava)
			{
				GUIManager.instance.TheLavaRises();
				GamefeelHandler.instance.AddPerlinShake(5f, 3f);
			}
			else
			{
				_ = risingFieldType;
				_ = 2;
			}
			shownLavaRisingMessage = true;
		}
		if (isGloom && gloomAmount < 1f)
		{
			gloomAmount += Time.deltaTime;
			Shader.SetGlobalFloat("HeightFogAmount", gloomAmount);
		}
		timeTraveled += Time.deltaTime;
		float num = Mathf.Lerp(startHeight, topTransform.position.y, timeTraveled / travelTime);
		lava.MovePosition(new Vector3(((Component)lava).transform.position.x, num, ((Component)lava).transform.position.z));
		if (timeTraveled > travelTime)
		{
			EndRising();
		}
	}

	[PunRPC]
	public void RPC_SyncLava(bool started, bool ended, float time, float timeWaited)
	{
		RecieveLavaData(started, ended, time, timeWaited);
	}

	private bool ReadyToStart()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Singleton<OrbFogHandler>.Instance.PlayersAreResting)
		{
			return false;
		}
		if (waitForEvent)
		{
			return false;
		}
		if (Object.op_Implicit((Object)(object)heightMinimumTransform))
		{
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if (allCharacter.data.fullyConscious && allCharacter.Center.y > heightMinimumTransform.position.y)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void RecieveLavaData(bool started, bool ended, float time, float timeWaited)
	{
		if ((!this.started & started) && risingFieldType == RisingFieldType.VoidGhosts)
		{
			ActivateRisingSouls(blendImmediately: true);
		}
		this.started = started;
		this.ended = ended;
		timeTraveled = time;
		secondsWaitedToStart = timeWaited;
	}

	public void StartWaiting()
	{
		if (!(secondsWaitedToStart > 0f))
		{
			secondsWaitedToStart = 0.02f;
		}
	}

	private void EndRising()
	{
		ended = true;
	}

	private void ActivateRisingSouls(bool blendImmediately)
	{
		if ((Object)(object)fogPlane != (Object)null)
		{
			fogPlane.SetActive(true);
		}
		Shader.SetGlobalFloat("HeightFogSpirit", 1f);
		if (blendImmediately)
		{
			Shader.SetGlobalFloat("HeightFogAmount", 1f);
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(BlendFogOnRoutine());
		}
		static IEnumerator BlendFogOnRoutine()
		{
			float normalizedTime = 0f;
			while (normalizedTime < 1f)
			{
				Shader.SetGlobalFloat("HeightFogAmount", normalizedTime);
				normalizedTime += Time.deltaTime;
				yield return null;
			}
		}
	}

	private void TestSoul(int value)
	{
		if (value == 1 && risingFieldType == RisingFieldType.VoidGhosts)
		{
			ActivateRisingSouls(blendImmediately: false);
			GUIManager.instance.TheGhostsRise();
			if (PhotonNetwork.IsMasterClient)
			{
				StartWaiting();
			}
		}
	}
}
