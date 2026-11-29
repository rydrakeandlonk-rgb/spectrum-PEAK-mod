using System;
using UnityEngine;
using Zorro.Core;

public class Frisbee : MonoBehaviour
{
	public Item item;

	public float liftForce = 10f;

	public float velocityForLift = 10f;

	private Vector3 startedThrowPosition;

	private bool throwValidForAchievement;

	private float throwDistance
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Distance(startedThrowPosition, item.Center()) * CharacterStats.unitsToMeters;
		}
	}

	private void OnEnable()
	{
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Combine(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
		GlobalEvents.OnItemRequested = (Action<Item, Character>)Delegate.Combine(GlobalEvents.OnItemRequested, new Action<Item, Character>(TestRequestedItem));
	}

	private void OnDisable()
	{
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Remove(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
		GlobalEvents.OnItemRequested = (Action<Item, Character>)Delegate.Remove(GlobalEvents.OnItemRequested, new Action<Item, Character>(TestRequestedItem));
	}

	private void OnItemThrown(Item obj)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)obj == (Object)(object)item)
		{
			startedThrowPosition = obj.Center();
			throwValidForAchievement = true;
		}
	}

	private void FixedUpdate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)item.holderCharacter == (Object)null)
		{
			float num = velocityForLift;
			Vector3 linearVelocity = item.rig.linearVelocity;
			float num2 = Mathf.InverseLerp(0f, num, linearVelocity.sqrMagnitude);
			Vector3 up = ((Component)this).transform.up;
			float num3 = Mathf.Clamp01(Vector3.Dot(up, Vector3.up));
			item.rig.AddForce(up * (num3 * liftForce * num2));
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody rig = item.rig;
		rig.linearVelocity *= 0.5f;
		if (throwValidForAchievement)
		{
			int layer = collision.gameObject.layer;
			if ((LayerMask.op_Implicit(HelperFunctions.terrainMapMask) & (1 << layer)) != 0)
			{
				throwValidForAchievement = false;
			}
			else if ((LayerMask.GetMask(new string[1] { "Water" }) & (1 << layer)) != 0)
			{
				throwValidForAchievement = false;
			}
		}
	}

	private void TestRequestedItem(Item requestedItem, Character character)
	{
		if (throwValidForAchievement && character.IsLocal && (Object)(object)requestedItem == (Object)(object)item && throwDistance >= 100f)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.UltimateBadge);
		}
	}
}
