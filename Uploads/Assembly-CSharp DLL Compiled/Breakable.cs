using System;
using System.Collections.Generic;
using Peak;
using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class Breakable : MonoBehaviour
{
	private Item item;

	public bool breakOnCollision;

	public float minBreakVelocity;

	public List<GameObject> instantiateOnBreak;

	public float alternateChance;

	public List<GameObject> alternateInstantiateOnBreak;

	public List<SFX_Instance> breakSFX;

	public List<GameObject> instantiateNonItemOnBreak;

	public List<Transform> instantiatePoints;

	public bool spawnsItemsKinematic;

	public bool playAnimationOnInstantiatedObject;

	public string animString;

	public bool ragdollCharacterOnBreak;

	[HideInInspector]
	public Rigidbody rig;

	private bool alreadyBroke;

	[HideInInspector]
	public Vector3 lastVelocity;

	public float pushForce = 2f;

	public float wholeBodyPushForce = 1f;

	private void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
		rig = ((Component)this).GetComponent<Rigidbody>();
	}

	private void Start()
	{
		if (!rig.isKinematic)
		{
			((Component)this).gameObject.AddComponent<BreakableHelper>().breakable = this;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)item).photonView.IsMine && item.itemState == ItemState.Ground && breakOnCollision && Object.op_Implicit((Object)(object)item.rig))
		{
			Vector3 relativeVelocity = collision.relativeVelocity;
			if (relativeVelocity.magnitude > minBreakVelocity)
			{
				Break(collision);
			}
		}
	}

	public virtual void Break(Collision coll)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		if (alreadyBroke)
		{
			return;
		}
		alreadyBroke = true;
		Item item = null;
		for (int i = 0; i < breakSFX.Count; i++)
		{
			breakSFX[i].Play(((Component)this).transform.position);
		}
		if (ragdollCharacterOnBreak)
		{
			Character componentInParent = ((Component)coll.transform).GetComponentInParent<Character>();
			if (Object.op_Implicit((Object)(object)componentInParent))
			{
				Rigidbody componentInParent2 = ((Component)coll.transform).GetComponentInParent<Rigidbody>();
				Vector3 val = lastVelocity.normalized * pushForce;
				componentInParent.AddForceToBodyPart(componentInParent2, val * pushForce, val * wholeBodyPushForce);
				componentInParent.Fall(2f, 15f);
			}
		}
		if (alternateChance > 0f && Random.value < alternateChance)
		{
			instantiateOnBreak = alternateInstantiateOnBreak;
			spawnsItemsKinematic = false;
		}
		RaycastHit val2 = default;
		for (int j = 0; j < instantiateOnBreak.Count; j++)
		{
			item = PhotonNetwork.Instantiate("0_Items/" + ((Object)instantiateOnBreak[j]).name, instantiatePoints[j].position, instantiatePoints[j].rotation, (byte)0, (object[])null).GetComponent<Item>();
			if (!Object.op_Implicit((Object)(object)item))
			{
				continue;
			}
			if (this.item.data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out var value))
			{
				((MonoBehaviourPun)item).photonView.RPC("SetCookedAmountRPC", (RpcTarget)0, new object[1] { value.Value });
			}
			if (spawnsItemsKinematic)
			{
				Vector3 point = coll.contacts[0].point;
				if (Physics.Linecast(point + coll.contacts[0].normal, point - coll.contacts[0].normal, ref val2, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)))
				{
					point = val2.point;
					((MonoBehaviourPun)this.item).photonView.RPC("RPC_SpawnItemKinematic", (RpcTarget)0, new object[3]
					{
						((MonoBehaviourPun)item).photonView,
						point,
						val2.normal
					});
				}
			}
			else
			{
				item.rig.linearVelocity = this.item.rig.linearVelocity;
				item.rig.angularVelocity = this.item.rig.angularVelocity;
			}
		}
		((MonoBehaviourPun)this.item).photonView.RPC("RPC_BroadcastBreak", (RpcTarget)0, Array.Empty<object>());
		PhotonNetwork.Destroy(((Component)this).gameObject);
	}

	[PunRPC]
	private void RPC_BroadcastBreak()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < instantiateNonItemOnBreak.Count; i++)
		{
			Rigidbody component = Object.Instantiate<GameObject>(instantiateNonItemOnBreak[i], ((Component)this).transform.position, ((Component)this).transform.rotation).GetComponent<Rigidbody>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.linearVelocity = item.rig.linearVelocity;
				component.angularVelocity = item.rig.angularVelocity;
			}
		}
	}

	[PunRPC]
	private void RPC_SpawnItemKinematic(PhotonView view, Vector3 pos, Vector3 normal)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Item component = ((Component)view).GetComponent<Item>();
		component.SetKinematic(value: true);
		component.transform.position = pos;
		component.transform.up = normal;
		TryPlayAnimation(component);
	}

	private void TryPlayAnimation(Item newItem)
	{
		if (playAnimationOnInstantiatedObject)
		{
			Animator componentInChildren = ((Component)newItem).GetComponentInChildren<Animator>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.Play(animString, 0, 0f);
			}
		}
	}
}
