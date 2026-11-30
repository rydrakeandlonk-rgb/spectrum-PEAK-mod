using System;
using Peak.Network;
using Photon.Pun;
using UnityEngine;

public class MagicBugle : ItemComponent
{
	public float initialTootCost;

	public float totalTootTime;

	private bool tooting;

	private float fuel;

	public Action_ApplyMassAffliction massAffliction;

	private float tootTick;

	public float currentFuel => fuel;

	public override void Awake()
	{
		base.Awake();
		Item item = base.item;
		item.OnPrimaryStarted = (Action)Delegate.Combine(item.OnPrimaryStarted, new Action(StartToot));
		Item item2 = base.item;
		item2.OnPrimaryCancelled = (Action)Delegate.Combine(item2.OnPrimaryCancelled, new Action(CancelToot));
	}

	public void OnDestroy()
	{
		Item item = base.item;
		item.OnPrimaryHeld = (Action)Delegate.Remove(item.OnPrimaryHeld, new Action(StartToot));
		Item item2 = base.item;
		item2.OnPrimaryCancelled = (Action)Delegate.Remove(item2.OnPrimaryCancelled, new Action(CancelToot));
	}

	public override void OnInstanceDataSet()
	{
		if (item.data != null && !ItemInstanceDataHandler.TryGetInstanceData(item.data.guid, out var _))
		{
			Debug.Log((object)("Didn't have instance data entry for " + ((Object)this).name + ". Registering it now."), (Object)(object)item);
			ItemInstanceDataHandler.AddInstanceData(item.data);
		}
		if (HasData(DataEntryKey.Fuel))
		{
			fuel = GetData<FloatItemData>(DataEntryKey.Fuel).Value;
			item.SetUseRemainingPercentage(fuel / totalTootTime);
		}
		else if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			fuel = totalTootTime;
			item.SetUseRemainingPercentage(1f);
			GetData<FloatItemData>(DataEntryKey.Fuel).Value = fuel;
		}
	}

	private void Update()
	{
		UpdateToot();
	}

	private void UpdateToot()
	{
		if (!tooting || !((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		fuel -= Time.deltaTime;
		if (fuel <= 0f)
		{
			fuel = 0f;
			CancelToot();
		}
		else
		{
			tootTick -= Time.deltaTime;
			if (tootTick <= 0f)
			{
				massAffliction.RunAction();
				tootTick = 0.1f;
			}
		}
		UpdateFuel();
	}

	private void StartToot()
	{
		if (fuel >= initialTootCost)
		{
			fuel -= initialTootCost;
			tooting = true;
			UpdateFuel();
		}
	}

	private void UpdateFuel()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			GetData<FloatItemData>(DataEntryKey.Fuel).Value = fuel;
			item.SetUseRemainingPercentage(fuel / totalTootTime);
		}
	}

	private void CancelToot()
	{
		tooting = false;
		if (((MonoBehaviourPun)this).photonView.IsMine && !NetCode.Session.IsHost)
		{
			((MonoBehaviourPun)item).photonView.RPC("SetItemInstanceDataRPC", (RpcTarget)2, new object[1] { item.data });
		}
	}
}
