using System;
using System.Collections;
using Peak;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class CharacterBackpackHandler : MonoBehaviour
{
	private Character character;

	private CharacterItems characterItems;

	private PhotonView photonView;

	public BackpackOnBackVisuals backpackVisuals;

	public BackpackOnBackVisuals fannypackVisuals;

	public BackpackOnBackVisuals jetpackVisuals;

	public BackpackOnBackVisuals rocketpackVisuals;

	public GameObject rocketPackFuse;

	public Jetpack jetpack;

	public ParticleSystem fuelFlame;

	public SFX_Instance fuelFlameSFX;

	private bool lastShow;

	public SFX_Instance[] wearSFX;

	private bool t;

	public BackpackOnBackVisuals activeBackpackVisuals
	{
		get
		{
			if (character.player.backpackSlot.backpackType == BackpackSlot.BackpackType.Backpack)
			{
				return backpackVisuals;
			}
			if (character.player.backpackSlot.backpackType == BackpackSlot.BackpackType.Fannypack)
			{
				return fannypackVisuals;
			}
			if (character.player.backpackSlot.backpackType == BackpackSlot.BackpackType.Jetpack)
			{
				return jetpackVisuals;
			}
			if (character.player.backpackSlot.backpackType == BackpackSlot.BackpackType.Rocketpack)
			{
				return rocketpackVisuals;
			}
			return backpackVisuals;
		}
	}

	private void Awake()
	{
		character = ((Component)this).GetComponent<Character>();
		characterItems = ((Component)this).GetComponent<CharacterItems>();
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void LateUpdate()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		BackpackSlot.BackpackType backpackType = character.player.backpackSlot.backpackType;
		bool flag = characterItems.currentSelectedSlot.IsSome && characterItems.currentSelectedSlot.Value == 3;
		bool flag2 = backpackType != BackpackSlot.BackpackType.None && !flag;
		bool num = flag2 && (!((MonoBehaviourPun)character).photonView.IsMine || MainCameraMovement.IsSpectating);
		rocketPackFuse.SetActive((character.player.backpackSlot.backpackType == BackpackSlot.BackpackType.Rocketpack) & flag2);
		if (num)
		{
			activeBackpackVisuals.SetViewActive(active: true);
		}
		else
		{
			backpackVisuals.SetViewActive(active: false);
			fannypackVisuals.SetViewActive(active: false);
			jetpackVisuals.SetViewActive(active: false);
			rocketpackVisuals.SetViewActive(active: false);
		}
		if (flag2)
		{
			if (!t)
			{
				for (int i = 0; i < wearSFX.Length; i++)
				{
					wearSFX[i].Play(character.refs.hip.transform.position);
				}
			}
			t = true;
		}
		else
		{
			t = false;
		}
		if (!lastShow & flag2)
		{
			if (PhotonNetwork.IsMasterClient)
			{
				((MonoBehaviour)this).StartCoroutine(RefreshVisualsDelayed());
			}
			activeBackpackVisuals.RefreshPocketBehaviors(character.player);
		}
		else if (lastShow && !flag2 && PhotonNetwork.IsMasterClient)
		{
			activeBackpackVisuals.RemoveVisuals();
		}
		lastShow = flag2;
	}

	private IEnumerator RefreshVisualsDelayed()
	{
		yield return null;
		activeBackpackVisuals.RefreshVisuals();
		if (activeBackpackVisuals.litRocketTime > 0f)
		{
			LightRocket(activeBackpackVisuals.litRocketTime);
			activeBackpackVisuals.litRocketTime = -1f;
		}
	}

	public void StashInBackpack(Character interactor, byte backpackSlotID)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		CharacterItems items = interactor.refs.items;
		if (!items.currentSelectedSlot.IsNone && !interactor.player.GetItemSlot(items.currentSelectedSlot.Value).IsEmpty())
		{
			photonView.RPC("RPCAddItemToCharacterBackpack", (RpcTarget)0, new object[3]
			{
				((Component)interactor.player).GetComponent<PhotonView>(),
				items.currentSelectedSlot.Value,
				backpackSlotID
			});
			interactor.player.EmptySlot(items.currentSelectedSlot);
			items.EquipSlot(Optionable<byte>.None);
		}
	}

	public void AddFuelToJetpack(Character interactor, float addedFuel = 50f)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)interactor.data.currentItem))
		{
			return;
		}
		CharacterItems items = interactor.refs.items;
		if (items.currentSelectedSlot.IsNone)
		{
			return;
		}
		ItemSlot itemSlot = interactor.player.GetItemSlot(items.currentSelectedSlot.Value);
		if (itemSlot != null && !itemSlot.IsEmpty())
		{
			interactor.player.EmptySlot(items.currentSelectedSlot);
			if (items.currentSelectedSlot.IsSome && items.currentSelectedSlot.Value == 250)
			{
				((MonoBehaviourPun)interactor).photonView.RPC("DestroyHeldItemRpc", (RpcTarget)0, Array.Empty<object>());
			}
			else
			{
				items.EquipSlot(Optionable<byte>.None);
			}
			photonView.RPC("RPCAddFuelToJetpack", (RpcTarget)0, new object[1] { addedFuel });
		}
	}

	[PunRPC]
	public void RPCAddFuelToJetpack(float addedFuel)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (character.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.Fuel, out var value))
		{
			value.Value = Mathf.Min(value.Value + addedFuel, 100f);
			if (character.player.backpackSlot.data.TryGetDataEntry<FloatItemData>(DataEntryKey.UseRemainingPercentage, out var value2))
			{
				value2.Value = value.Value / 100f;
			}
			fuelFlame.Play();
			fuelFlameSFX.Play(((Component)this).transform.position);
		}
	}

	[PunRPC]
	public void RPCAddItemToCharacterBackpack(PhotonView playerView, byte inventorySlotID, byte backpackSlotID)
	{
		if (!character.player.backpackSlot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
		{
			value = character.player.backpackSlot.data.RegisterNewEntry<BackpackData>(DataEntryKey.BackpackData);
		}
		ItemSlot itemSlot = ((Component)playerView).GetComponent<Player>().GetItemSlot(inventorySlotID);
		if (itemSlot != null)
		{
			value.AddItem(itemSlot.prefab, itemSlot.data, backpackSlotID);
			if (PhotonNetwork.IsMasterClient)
			{
				activeBackpackVisuals.RefreshVisuals();
			}
			activeBackpackVisuals.RefreshPocketBehaviors(character.player);
			if (character.IsLocal)
			{
				character.refs.afflictions.UpdateWeight();
			}
		}
	}

	public void LightRocket(float fuseTime)
	{
		((MonoBehaviourPun)character).photonView.RPC("RPCA_Light", (RpcTarget)0, new object[1] { fuseTime });
	}

	[PunRPC]
	public void RPCA_Light(float fuseTime)
	{
		if (!character.refs.movement.rocketActive)
		{
			character.refs.movement.rocketLit = true;
			((MonoBehaviour)this).StartCoroutine(LightRoutine());
		}
		IEnumerator LightRoutine()
		{
			rocketpackVisuals.rocketFX.RocketLight((3f - fuseTime) / 3f);
			yield return (object)new WaitForSeconds(fuseTime);
			if (PhotonNetwork.IsMasterClient && character.refs.movement.TryRocket())
			{
				((MonoBehaviourPun)character).photonView.RPC("RPCA_Fire", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	[PunRPC]
	public void RPCA_Fire()
	{
		((MonoBehaviour)this).StartCoroutine(FireRoutine());
		IEnumerator FireRoutine()
		{
			character.refs.movement.rocketLit = false;
			character.refs.movement.rocketActive = true;
			rocketpackVisuals.rocketFX.RocketFire();
			rocketpackVisuals.rocketColl.enabled = false;
			float t = 0f;
			while (t < 3f && character.refs.movement.rocketActive)
			{
				t += Time.fixedDeltaTime;
				yield return (object)new WaitForFixedUpdate();
			}
			rocketpackVisuals.rocketFX.RocketExtinguish();
			rocketpackVisuals.rocketColl.enabled = true;
			if (photonView.IsMine)
			{
				character.refs.items.DeleteMyBackpack();
			}
		}
	}
}
