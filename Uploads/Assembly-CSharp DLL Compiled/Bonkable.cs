using System;
using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class Bonkable : MonoBehaviour
{
	private Item item;

	public float minBonkVelocity = 5f;

	public bool decreaseMinVelocityIfRecentlyThrown;

	public float minBonkVelocityThrown = 5f;

	public float ragdollTime = 1f;

	public float bonkForce = 1000f;

	public float bonkRange = 3f;

	public SFX_Instance[] bonk;

	public float lastBonkedTime;

	private float bonkCooldown = 1f;

	private bool thrown;

	public bool bonkMassMultiplier;

	private void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	private void OnEnable()
	{
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Combine(GlobalEvents.OnItemThrown, new Action<Item>(TestItemThrown));
	}

	private void OnDisable()
	{
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Remove(GlobalEvents.OnItemThrown, new Action<Item>(TestItemThrown));
	}

	private void TestItemThrown(Item thrownItem)
	{
		if ((Object)(object)thrownItem == (Object)(object)item)
		{
			thrown = true;
		}
	}

	public bool VelocityAboveThreshold(Collision coll)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Vector3 relativeVelocity = coll.relativeVelocity;
		float magnitude = relativeVelocity.magnitude;
		if (thrown && decreaseMinVelocityIfRecentlyThrown)
		{
			return magnitude >= minBonkVelocityThrown;
		}
		return magnitude >= minBonkVelocity;
	}

	private void OnCollisionEnter(Collision coll)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)item).photonView.IsMine)
		{
			if ((LayerMask.op_Implicit(HelperFunctions.terrainMapMask) & (1 << ((Component)coll.transform).gameObject.layer)) != 0)
			{
				thrown = false;
			}
			if (item.itemState == ItemState.Ground && Object.op_Implicit((Object)(object)item.rig) && VelocityAboveThreshold(coll))
			{
				Bonk(coll);
			}
		}
	}

	private void Bonk(Collision coll)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Character componentInParent = coll.gameObject.GetComponentInParent<Character>();
		if (Object.op_Implicit((Object)(object)componentInParent) && Time.time > lastBonkedTime + bonkCooldown)
		{
			componentInParent.Fall(ragdollTime);
			for (int i = 0; i < bonk.Length; i++)
			{
				bonk[i].Play(((Component)this).transform.position);
			}
			lastBonkedTime = Time.time;
			Vector3 relativeVelocity;
			if (bonkMassMultiplier)
			{
				relativeVelocity = coll.relativeVelocity;
				componentInParent.AddForceAtPosition(-relativeVelocity.normalized * bonkForce * ((Component)item).GetComponent<ItemScaleSyncer>().currentScale, coll.contacts[0].point, bonkRange);
			}
			else
			{
				relativeVelocity = coll.relativeVelocity;
				componentInParent.AddForceAtPosition(-relativeVelocity.normalized * bonkForce, coll.contacts[0].point, bonkRange);
			}
		}
	}
}
