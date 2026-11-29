using System;
using Peak;
using Peak.Network;
using Photon.Pun;
using UnityEngine;

public class Candle : ItemComponent, IPunObservable
{
	[SerializeField]
	private bool lit;

	public string actionPromptWhenUnlit;

	public string actionPromptWhenLit;

	public float useTimeWhenUnlit;

	public float useTimeWhenLit;

	public float startingFuel;

	[SerializeField]
	private float fuel;

	public ParticleSystem fireParticle;

	public ParticleSystem fireParticle2;

	public GameObject awakeField;

	public Transform flameStartPos;

	public Transform flameEndPos;

	public SkinnedMeshRenderer candleRenderer;

	public GloomSafeZone gloomSafeZone;

	public SFX_Instance lightSFX;

	public SFX_Instance snuffSFX;

	public override void OnEnable()
	{
		Item item = base.item;
		item.onStashAction = (Action)Delegate.Combine(item.onStashAction, new Action(SnuffCandle));
	}

	public override void OnDisable()
	{
		Item item = base.item;
		item.onStashAction = (Action)Delegate.Remove(item.onStashAction, new Action(SnuffCandle));
	}

	private void Start()
	{
		fuel = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		if (HasData(DataEntryKey.FlareActive) && GetData<BoolItemData>(DataEntryKey.FlareActive).Value)
		{
			fireParticle.Play();
			gloomSafeZone.isLit = true;
		}
		if (Object.op_Implicit((Object)(object)FogSafeZoneManager.instance))
		{
			FogSafeZoneManager.instance.fogSafeZonesArray.Add(gloomSafeZone);
		}
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)FogSafeZoneManager.instance))
		{
			FogSafeZoneManager.instance.fogSafeZonesArray.Remove(gloomSafeZone);
		}
	}

	public override void OnInstanceDataSet()
	{
		if (HasData(DataEntryKey.FlareActive))
		{
			lit = GetData<BoolItemData>(DataEntryKey.FlareActive).Value;
			gloomSafeZone.isLit = lit;
		}
		fuel = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		item.SetUseRemainingPercentage(fuel / startingFuel);
		UpdateVisuals();
	}

	private void Update()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		if (awakeField.activeSelf != lit)
		{
			awakeField.SetActive(lit);
			if (lit)
			{
				MainModule main = fireParticle.main;
				main.prewarm = false;
				MainModule main2 = fireParticle2.main;
				main2.prewarm = false;
				fireParticle.Play();
				fireParticle2.Play();
			}
			else
			{
				fireParticle.Stop(false, (ParticleSystemStopBehavior)1);
				fireParticle2.Stop(false, (ParticleSystemStopBehavior)1);
			}
		}
		item.UIData.mainInteractPrompt = (lit ? actionPromptWhenLit : actionPromptWhenUnlit);
		item.usingTimePrimary = (lit ? useTimeWhenLit : useTimeWhenUnlit);
		GetData<OptionableIntItemData>(DataEntryKey.ItemUses).Value = ((fuel > 0f) ? (-1) : 0);
		UpdateFuel();
		UpdateVisuals();
	}

	private void UpdateVisuals()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		float num = fuel / startingFuel;
		candleRenderer.SetBlendShapeWeight(0, 100f - 100f * num);
		if (lit)
		{
			if (fuel == startingFuel)
			{
				((Component)fireParticle).transform.position = flameStartPos.position;
			}
			else if (fuel <= 0f)
			{
				((Component)fireParticle).transform.position = flameEndPos.position;
			}
			else
			{
				((Component)fireParticle).transform.position = Vector3.Lerp(flameEndPos.position, flameStartPos.position, num);
			}
		}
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
				SnuffCandle();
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

	public void ToggleCandle()
	{
		LightCandle(!lit);
	}

	public void SnuffCandle()
	{
		LightCandle(litValue: false);
	}

	public void LightCandle(bool litValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		MainModule main = fireParticle.main;
		main.prewarm = false;
		if (!lit & litValue)
		{
			lightSFX.Play(((Component)this).transform.position);
		}
		if (lit && !litValue)
		{
			snuffSFX.Play(((Component)this).transform.position);
		}
		lit = litValue;
		gloomSafeZone.isLit = lit;
		GetData<BoolItemData>(DataEntryKey.FlareActive).Value = lit;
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
	}
}
