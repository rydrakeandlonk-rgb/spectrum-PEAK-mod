using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Flare : ItemComponent, IPunObservable
{
	private TrackableNetworkObject trackable;

	public TrackNetworkedObject flareVFXPrefab;

	public Color flareColor;

	public override void Awake()
	{
		base.Awake();
		trackable = ((Component)this).GetComponent<TrackableNetworkObject>();
	}

	public override void OnInstanceDataSet()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (HasData(DataEntryKey.Color))
		{
			flareColor = GetData<ColorItemData>(DataEntryKey.Color).Value;
		}
	}

	private void Update()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		bool value = GetData<BoolItemData>(DataEntryKey.FlareActive).Value;
		item.UIData.canPocket = !value;
		item.UIData.canBackpack = !value;
		if (value && !trackable.hasTracker)
		{
			EnableFlareVisuals();
		}
		if (value && Object.op_Implicit((Object)(object)item.holderCharacter) && Singleton<MountainProgressHandler>.Instance.IsAtPeak(item.holderCharacter.Center) && !Singleton<PeakHandler>.Instance.summonedHelicopter && !Ascents.shouldRequireNadir)
		{
			((Component)this).GetComponent<PhotonView>().RPC("TriggerHelicopter", (RpcTarget)3, Array.Empty<object>());
		}
	}

	[PunRPC]
	public void TriggerHelicopter()
	{
		Singleton<PeakHandler>.Instance.SummonHelicopter();
	}

	public void LightFlare()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).GetComponent<PhotonView>();
		if (Object.op_Implicit((Object)(object)item.holderCharacter))
		{
			flareColor = item.holderCharacter.refs.customization.PlayerColor;
			flareColor.a = 1f;
			GetData<ColorItemData>(DataEntryKey.Color).Value = flareColor;
		}
		GetData<BoolItemData>(DataEntryKey.FlareActive).Value = true;
	}

	public void EnableFlareVisuals()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		TrackNetworkedObject component = ((Component)Object.Instantiate<TrackNetworkedObject>(flareVFXPrefab, ((Component)this).transform.position, ((Component)this).transform.rotation)).GetComponent<TrackNetworkedObject>();
		component.SetObject(trackable);
		MainModule main = ((Component)component).gameObject.GetComponent<ParticleSystem>().main;
		main.startColor = MinMaxGradient.op_Implicit(flareColor);
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (stream.IsWriting)
		{
			stream.SendNext((object)new Vector3(flareColor.r, flareColor.g, flareColor.b));
			stream.SendNext((object)GetData<BoolItemData>(DataEntryKey.FlareActive).Value);
			return;
		}
		Vector3 val = (Vector3)stream.ReceiveNext();
		flareColor = new Color(val.x, val.y, val.z, 1f);
		GetData<ColorItemData>(DataEntryKey.Color).Value = flareColor;
		GetData<BoolItemData>(DataEntryKey.FlareActive).Value = (bool)stream.ReceiveNext();
	}
}
