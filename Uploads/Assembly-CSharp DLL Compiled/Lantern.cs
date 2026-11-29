using System;
using DG.Tweening;
using DG.Tweening.Core;
using Peak;
using Peak.Network;
using Photon.Pun;
using UnityEngine;

public class Lantern : ItemComponent, IPunObservable
{
	public string actionPromptWhenUnlit;

	public string actionPromptWhenLit;

	public float useTimeWhenUnlit;

	public float useTimeWhenLit;

	public Light lanternLight;

	public AnimationCurve lightCurve;

	public float lightSpeed;

	public float lightIntensity = 10f;

	public float startingFuel;

	[SerializeField]
	private float fuel;

	public ParticleSystem fireParticle;

	public ParticleSystem lightParticle;

	private new Item item;

	private float currentLightIntensity;

	public bool activeByDefault;

	private GloomSafeZone safeZone;

	public SFX_Instance lightSFX;

	public SFX_Instance snuffSFX;

	private bool lit { get; set; }

	public override void Awake()
	{
		base.Awake();
		item = ((Component)this).GetComponent<Item>();
	}

	public override void OnEnable()
	{
		Item item = this.item;
		item.onStashAction = (Action)Delegate.Combine(item.onStashAction, new Action(SnuffLantern));
	}

	public override void OnDisable()
	{
		Item item = this.item;
		item.onStashAction = (Action)Delegate.Remove(item.onStashAction, new Action(SnuffLantern));
	}

	private void Start()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		safeZone = ((Component)this).GetComponent<GloomSafeZone>();
		if (HasData(DataEntryKey.FlareActive))
		{
			MainModule main = fireParticle.main;
			MainModule main2 = lightParticle.main;
			if (GetData<BoolItemData>(DataEntryKey.FlareActive).Value)
			{
				main.prewarm = true;
				fireParticle.Play();
				main2.prewarm = true;
				lightParticle.Play();
				if (Object.op_Implicit((Object)(object)safeZone))
				{
					safeZone.isLit = true;
				}
			}
		}
		if (activeByDefault && item.itemState == ItemState.Held)
		{
			((Component)lanternLight).gameObject.SetActive(false);
			fireParticle.Stop(false, (ParticleSystemStopBehavior)1);
			lightParticle.Stop(false, (ParticleSystemStopBehavior)1);
		}
		if (Object.op_Implicit((Object)(object)FogSafeZoneManager.instance) && Object.op_Implicit((Object)(object)safeZone))
		{
			FogSafeZoneManager.instance.fogSafeZonesArray.Add(safeZone);
		}
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)FogSafeZoneManager.instance) && Object.op_Implicit((Object)(object)safeZone))
		{
			FogSafeZoneManager.instance.fogSafeZonesArray.Remove(safeZone);
		}
	}

	public override void OnInstanceDataSet()
	{
		if (HasData(DataEntryKey.FlareActive))
		{
			lit = GetData<BoolItemData>(DataEntryKey.FlareActive).Value;
			if (Object.op_Implicit((Object)(object)safeZone))
			{
				safeZone.isLit = lit;
			}
		}
		fuel = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		item.SetUseRemainingPercentage(fuel / startingFuel);
	}

	private void Update()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.InRoom || (activeByDefault && item.rig.isKinematic))
		{
			return;
		}
		if (((Component)lanternLight).gameObject.activeSelf != lit)
		{
			((Component)lanternLight).gameObject.SetActive(lit);
			if (lit)
			{
				MainModule main = fireParticle.main;
				main.prewarm = false;
				MainModule main2 = lightParticle.main;
				main2.prewarm = false;
				fireParticle.Play();
				lightParticle.Play();
				currentLightIntensity = 0f;
				DOTween.To((DOGetter<float>)(() => currentLightIntensity), (DOSetter<float>)((float x) =>
				{
					currentLightIntensity = x;
				}), lightIntensity, 1f);
			}
			else
			{
				fireParticle.Stop(false, (ParticleSystemStopBehavior)1);
				lightParticle.Stop(false, (ParticleSystemStopBehavior)1);
			}
		}
		lanternLight.intensity = lightCurve.Evaluate(Time.time * lightSpeed) * currentLightIntensity;
		item.UIData.mainInteractPrompt = (lit ? actionPromptWhenLit : actionPromptWhenUnlit);
		item.usingTimePrimary = (lit ? useTimeWhenLit : useTimeWhenUnlit);
		GetData<OptionableIntItemData>(DataEntryKey.ItemUses).Value = ((fuel > 0f) ? (-1) : 0);
		UpdateFuel();
	}

	private void UpdateFuel()
	{
		if (!lit || !((MonoBehaviourPunCallbacks)(object)this).HasAuthority())
		{
			return;
		}
		fuel -= Time.deltaTime;
		if (fuel <= 0f)
		{
			fuel = 0f;
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				SnuffLantern();
			}
		}
		GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value = fuel;
		item.SetUseRemainingPercentage(fuel / startingFuel);
	}

	private FloatItemData SetupDefaultFuel()
	{
		return new FloatItemData
		{
			Value = startingFuel
		};
	}

	public void ToggleLantern()
	{
		LightLantern(!lit);
	}

	public void SnuffLantern()
	{
		LightLantern(litValue: false);
	}

	public void LightLantern(bool litValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		MainModule main = fireParticle.main;
		main.prewarm = false;
		MainModule main2 = lightParticle.main;
		main2.prewarm = false;
		if (!lit & litValue)
		{
			lightSFX.Play(((Component)this).transform.position);
		}
		if (lit && !litValue)
		{
			snuffSFX.Play(((Component)this).transform.position);
		}
		lit = litValue;
		GetData<BoolItemData>(DataEntryKey.FlareActive).Value = lit;
		if (Object.op_Implicit((Object)(object)safeZone))
		{
			safeZone.isLit = lit;
		}
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)lit);
			return;
		}
		object obj = stream.ReceiveNext();
		lit = (bool)obj;
		if (Object.op_Implicit((Object)(object)safeZone))
		{
			safeZone.isLit = lit;
		}
	}
}
