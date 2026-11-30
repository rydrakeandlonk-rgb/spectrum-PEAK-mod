using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;
using Zorro.Settings;

public class Mandrake : ItemComponent
{
	public new Item item;

	public Animator anim;

	public SFX_Instance sfxScream;

	public PhotonView view;

	public float screamWaitMin;

	public float screamWaitMax;

	private float _time;

	private float screamWaitTime = 3f;

	private float currentScreamTime;

	private MandrakeScreamFX mandrakeScreamFX;

	private SFX_Player.SoundEffectHandle handle;

	public ParticleSystem vfxScream;

	private bool _closeToSomebody = true;

	private bool _screaming;

	public float nearPlayersDistance = 20f;

	private SFXVolumeSetting sfxVolumeSetting;

	private MasterVolumeSetting masterVolumeSetting;

	public TimeEvent timeEvent;

	private float checkTime;

	[SerializeField]
	private float waitBeforeScreamTime;

	public bool screaming
	{
		get
		{
			return _screaming;
		}
		set
		{
			anim.SetBool("Scream", value);
			_screaming = value;
			if (!value)
			{
				((Behaviour)timeEvent).enabled = false;
			}
		}
	}

	public override void Awake()
	{
		base.Awake();
	}

	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom)
		{
			yield return null;
		}
		CheckNearby();
		if (HasData(DataEntryKey.Used))
		{
			waitBeforeScreamTime = Random.Range(screamWaitMin, screamWaitMax);
		}
		else
		{
			waitBeforeScreamTime = screamWaitMax;
			GetData<BoolItemData>(DataEntryKey.Used).Value = true;
		}
		sfxVolumeSetting = GameHandler.Instance.SettingsHandler.GetSetting<SFXVolumeSetting>();
		masterVolumeSetting = GameHandler.Instance.SettingsHandler.GetSetting<MasterVolumeSetting>();
	}

	private void CheckNearby()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		checkTime += Time.deltaTime;
		if (!(checkTime > 1f))
		{
			return;
		}
		bool closeToSomebody = false;
		checkTime = 0f;
		if (item.cooking.timesCookedLocal > 0)
		{
			((Behaviour)this).enabled = false;
			closeToSomebody = false;
			screaming = false;
			return;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (Vector3.Distance(((Component)this).transform.position, allCharacter.Center) < nearPlayersDistance && allCharacter.data.fullyConscious)
			{
				closeToSomebody = true;
				break;
			}
		}
		_closeToSomebody = closeToSomebody;
	}

	public void Update()
	{
		CheckNearby();
		CheckScream();
	}

	private void CheckScream()
	{
		if (PhotonNetwork.IsMasterClient && _closeToSomebody && !screaming && (item.itemState != ItemState.Ground || (item.itemState == ItemState.Ground && !item.rig.isKinematic)))
		{
			_time += Time.deltaTime;
			if (_time > waitBeforeScreamTime)
			{
				view.RPC("RPC_Scream", (RpcTarget)0, Array.Empty<object>());
				_time = 0f;
				waitBeforeScreamTime = Random.Range(screamWaitMin, screamWaitMax);
			}
		}
		bool flag = ((FloatSetting)sfxVolumeSetting).Value > 0.01f && ((FloatSetting)masterVolumeSetting).Value > 0.01f;
		((Behaviour)timeEvent).enabled = screaming & flag;
	}

	[PunRPC]
	public void RPC_Scream()
	{
		((MonoBehaviour)this).StartCoroutine(ScreamRoutine());
	}

	private IEnumerator ScreamRoutine()
	{
		if (item.cooking.timesCookedLocal > 0)
		{
			if (screaming)
			{
				screaming = false;
			}
			yield break;
		}
		screaming = true;
		while (currentScreamTime < screamWaitTime && item.cooking.timesCookedLocal <= 0)
		{
			currentScreamTime += Time.deltaTime;
			GetData<FloatItemData>(DataEntryKey.ScreamTime).Value = currentScreamTime;
			yield return null;
		}
		screaming = false;
		currentScreamTime = 0f;
	}

	public override void OnDisable()
	{
		screaming = false;
	}

	private void OnDestroy()
	{
		SFX_Player.StopPlaying(handle);
	}

	public override void OnInstanceDataSet()
	{
		currentScreamTime = GetData<FloatItemData>(DataEntryKey.ScreamTime).Value;
		if (currentScreamTime > 0f && !screaming)
		{
			((MonoBehaviour)this).StartCoroutine(ScreamRoutine());
		}
	}
}
